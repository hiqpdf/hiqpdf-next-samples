using HiQPdf.Next;

namespace HiQPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- HtmlToPdf.Basic [arguments]
    public static class HtmlToPdf_Basic
    {
        public static void Run(string[] args)
        {
            // Set the serial number from an environment variable; without it the output is watermarked (demo mode).
            string? serialNumber = Environment.GetEnvironmentVariable("HIQPDF_SERIAL_NUMBER");
            if (!string.IsNullOrEmpty(serialNumber))
                Licensing.SerialNumber = serialNumber;

            string url = args.Length > 0 ? args[0] : "https://www.hiqpdf.com";

            var converter = new HtmlToPdf();
            byte[] pdf = converter.ConvertUrlToMemory(url);
            File.WriteAllBytes(SampleFiles.Output("url.pdf"), pdf);
            Console.WriteLine($"output/url.pdf: {pdf.Length:N0} bytes");

            // Converter instances are not reusable: create a new one for every conversion.
            // HTML string; the base URL resolves relative images, CSS and links
            converter = new HtmlToPdf();
            string html = "<html><body><h1>Hello from HiQPdf Next</h1><p>Converted on " + DateTime.Now + "</p></body></html>";
            pdf = converter.ConvertHtmlToMemory(html, "https://www.hiqpdf.com");
            File.WriteAllBytes(SampleFiles.Output("string.pdf"), pdf);
            Console.WriteLine($"output/string.pdf: {pdf.Length:N0} bytes");
        }
    }
}
