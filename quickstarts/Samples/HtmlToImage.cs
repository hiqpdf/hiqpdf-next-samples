using HiQPdf.Next;

namespace HiQPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- HtmlToImage [arguments]
    public static class HtmlToImage_Quickstart
    {
        public static void Run(string[] args)
        {
            // Set the serial number from an environment variable; without it the output is watermarked (demo mode).
            string? serialNumber = Environment.GetEnvironmentVariable("HIQPDF_SERIAL_NUMBER");
            if (!string.IsNullOrEmpty(serialNumber))
                Licensing.SerialNumber = serialNumber;

            var converter = new HtmlToImage();
            converter.BrowserWidth = 1280;
            converter.ConvertEntirePage = true;

            byte[] png = converter.ConvertUrlToMemory(args.Length > 0 ? args[0] : "https://www.hiqpdf.com", ImageType.Png);
            File.WriteAllBytes(SampleFiles.Output("page.png"), png);
            Console.WriteLine($"output/page.png: {png.Length:N0} bytes");
        }
    }
}
