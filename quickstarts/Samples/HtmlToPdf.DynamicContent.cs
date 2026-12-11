using HiQPdf.Next;

namespace HiQPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- HtmlToPdf.DynamicContent [arguments]
    public static class HtmlToPdf_DynamicContent
    {
        public static void Run(string[] args)
        {
            // Set the serial number from an environment variable; without it the output is watermarked (demo mode).
            string? serialNumber = Environment.GetEnvironmentVariable("HIQPDF_SERIAL_NUMBER");
            if (!string.IsNullOrEmpty(serialNumber))
                Licensing.SerialNumber = serialNumber;

            var converter = new HtmlToPdf();
            converter.RunJavaScript = true;
            converter.HtmlLoadedTimeout = 120;      // seconds
            converter.WaitBeforeConvert = 2;          // wait 2 s after load for scripts to finish

            // Alternative: start the conversion when the page contains an element matching a CSS selector
            // converter.WaitForSelector = "#content-loaded";

            // Alternative: the page decides when it is ready and calls hiqPdfConverter_startConversion()
            // converter.TriggerMode = ConversionTriggerMode.Manual;

            byte[] pdf = converter.ConvertUrlToMemory(args.Length > 0 ? args[0] : "https://www.hiqpdf.com");
            File.WriteAllBytes(SampleFiles.Output("dynamic.pdf"), pdf);
            Console.WriteLine("output/dynamic.pdf written");
        }
    }
}
