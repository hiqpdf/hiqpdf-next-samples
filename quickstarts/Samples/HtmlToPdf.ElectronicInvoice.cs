using HiQPdf.Next;

namespace HiQPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- HtmlToPdf.ElectronicInvoice [invoice.xml] [invoice.html]
    public static class HtmlToPdf_ElectronicInvoice
    {
        public static void Run(string[] args)
        {
            // Set the serial number from an environment variable; without it the output is watermarked (demo mode).
            string? serialNumber = Environment.GetEnvironmentVariable("HIQPDF_SERIAL_NUMBER");
            if (!string.IsNullOrEmpty(serialNumber))
                Licensing.SerialNumber = serialNumber;

            string xmlFile = args.Length > 0 ? args[0] : SampleFiles.Input("Invoice_EN_16931.xml");
            string htmlFile = args.Length > 1 ? args[1] : SampleFiles.Input("Electronic_Invoice.html");

            // The profile, the document type and the invoice number are read from the Factur-X / ZUGFeRD XML
            ElectronicInvoice invoice = ElectronicInvoice.FromFile(xmlFile);

            var converter = new HtmlToPdf();
            // An electronic invoice is a PDF/A-3 document; PdfUa1PdfA3a also makes the invoice page accessible
            converter.Document.PdfStandard = PdfStandard.PdfUa1PdfA3a;
            converter.Document.Properties.Title = "Invoice " + invoice.InvoiceNumber;
            converter.Document.Properties.Language = "en-US";
            converter.Document.AddElectronicInvoice(invoice);
            // Open the Attachments panel, where the invoice XML is listed
            converter.Document.Viewer.PageMode = PdfPageMode.Attachments;

            string baseUrl = new Uri(Path.GetDirectoryName(Path.GetFullPath(htmlFile))! + Path.DirectorySeparatorChar).AbsoluteUri;
            byte[] pdf = converter.ConvertHtmlToMemory(File.ReadAllText(htmlFile), baseUrl);

            File.WriteAllBytes(SampleFiles.Output("electronic-invoice.pdf"), pdf);
            Console.WriteLine($"output/electronic-invoice.pdf written ({invoice.Profile} {invoice.DocumentType} {invoice.InvoiceNumber}, embedded as {invoice.FileName})");
        }
    }
}
