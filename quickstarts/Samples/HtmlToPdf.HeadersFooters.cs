using HiQPdf.Next;

namespace HiQPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- HtmlToPdf.HeadersFooters [arguments]
    public static class HtmlToPdf_HeadersFooters
    {
        public static void Run(string[] args)
        {
            // Set the serial number from an environment variable; without it the output is watermarked (demo mode).
            string? serialNumber = Environment.GetEnvironmentVariable("HIQPDF_SERIAL_NUMBER");
            if (!string.IsNullOrEmpty(serialNumber))
                Licensing.SerialNumber = serialNumber;

            var converter = new HtmlToPdf();
            var o = converter.Document;

            var header = o.PdfHtmlHeader;
            header.Html = "<div style='font:12px Arial;color:#555;border-bottom:1px solid #ccc'>HiQPdf Next — sample header</div>";
            header.HtmlBaseUrl = "https://www.hiqpdf.com";
            header.Height = 40;

            var footer = o.PdfHtmlFooter;
            footer.Html = "<div style='font:10px Arial;text-align:right'>Page {page_number} of {total_pages}</div>";
            footer.HtmlBaseUrl = "https://www.hiqpdf.com";
            footer.Height = 30;
            footer.ShowInFirstPage = true;

            byte[] pdf = converter.ConvertUrlToMemory(args.Length > 0 ? args[0] : "https://www.hiqpdf.com");
            File.WriteAllBytes(SampleFiles.Output("headers-footers.pdf"), pdf);
            Console.WriteLine("output/headers-footers.pdf written");
        }
    }
}
