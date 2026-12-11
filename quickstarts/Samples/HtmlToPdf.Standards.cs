using HiQPdf.Next;

namespace HiQPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- HtmlToPdf.Standards [arguments]
    public static class HtmlToPdf_Standards
    {
        public static void Run(string[] args)
        {
            // Set the serial number from an environment variable; without it the output is watermarked (demo mode).
            string? serialNumber = Environment.GetEnvironmentVariable("HIQPDF_SERIAL_NUMBER");
            if (!string.IsNullOrEmpty(serialNumber))
                Licensing.SerialNumber = serialNumber;

            var converter = new HtmlToPdf();
            var o = converter.Document;
            // the structure of the tagged document comes from the HTML: headings, lists, table header cells, image alternate text
            o.PdfStandard = PdfStandard.PdfUa1PdfA2b;       // PdfUa1, PdfA2b, PdfUa1PdfA2b, ...
            converter.Document.Properties.Language = "en-US";
            converter.Document.Properties.Title = "Accessible, archivable sample";

            byte[] pdf = converter.ConvertUrlToMemory(args.Length > 0 ? args[0] : "https://www.hiqpdf.com");
            File.WriteAllBytes(SampleFiles.Output("pdfua-pdfa.pdf"), pdf);
            Console.WriteLine("output/pdfua-pdfa.pdf written");
        }
    }
}
