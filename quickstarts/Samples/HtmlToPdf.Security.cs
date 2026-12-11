using HiQPdf.Next;

namespace HiQPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- HtmlToPdf.Security [arguments]
    public static class HtmlToPdf_Security
    {
        public static void Run(string[] args)
        {
            // Set the serial number from an environment variable; without it the output is watermarked (demo mode).
            string? serialNumber = Environment.GetEnvironmentVariable("HIQPDF_SERIAL_NUMBER");
            if (!string.IsNullOrEmpty(serialNumber))
                Licensing.SerialNumber = serialNumber;

            var converter = new HtmlToPdf();
            var sec = converter.Document.Security;
            sec.OpenPassword = "open-me";
            sec.PermissionsPassword = "owner-secret";
            sec.AllowPrinting = true;
            sec.AllowCopyContent = false;
            sec.AllowEditContent = false;

            var info = converter.Document.Properties;
            info.Title = "Protected sample";
            info.Author = "HiQPdf Software";

            byte[] pdf = converter.ConvertHtmlToMemory("<h1>Protected</h1><p>Open with the user password.</p>", "https://www.hiqpdf.com");
            File.WriteAllBytes(SampleFiles.Output("secured.pdf"), pdf);
            Console.WriteLine("output/secured.pdf written");
        }
    }
}
