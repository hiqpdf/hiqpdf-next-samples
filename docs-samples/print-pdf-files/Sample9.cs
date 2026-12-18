using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using HiQPdf.Next;

public static class PrintPdfSample
{
    // Prints a PDF file on the named printer, or on the default printer when the name is null,
    // and returns the number of printed pages
    public static async Task<int> PrintPdfFileAsync(string pdfFilePath, string printerName, CancellationToken cancellationToken)
    {
        // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
        // Licensing.SerialNumber = "your-serial-number";

        foreach (PdfPrinterInfo printerInfo in PdfPrinter.GetPrinters())
            Console.WriteLine("{0}{1}", printerInfo.Name, printerInfo.IsDefault ? " (default printer)" : "");

        if (printerName == null)
            printerName = PdfPrinter.GetDefaultPrinterName();
        if (printerName == null)
            throw new InvalidOperationException("No default printer is set");

        // The paper sizes, paper sources and features of the printer
        PdfPrinterCapabilities capabilities = PdfPrinter.GetPrinterCapabilities(printerName);

        // One printer object for each print job
        PdfPrinter pdfPrinter = new PdfPrinter
        {
            PrinterName = printerName,
            JobName = Path.GetFileName(pdfFilePath),

            // Matched by name against the paper sizes of the printer
            PaperSize = new PdfPrinterPaperSize("A4"),
            Orientation = PdfPrinterOrientation.Auto,
            ColorMode = capabilities.ColorSupported ? PdfPrinterColorMode.Color : PdfPrinterColorMode.Grayscale,

            // Pages 1 to 3 and page 5 to the end, two collated copies
            PageRanges = "1-3,5-",
            Copies = 2,
            Collate = true,
            Duplex = capabilities.DuplexSupported ? PdfPrinterDuplex.LongEdge : PdfPrinterDuplex.OneSided,

            // Only the pages larger than the printable area are reduced, 18 points of margin
            Scaling = PdfPrinterScaling.ShrinkToFit,
            Margins = new PdfPrinterMargins(18)
        };

        // Raised before every printed sheet side
        pdfPrinter.PrintPage += (sender, e) =>
        {
            Console.WriteLine("Page {0} on sheet side {1} of {2}", e.PageNumber, e.SheetNumber, e.SheetCount);
        };

        try
        {
            PdfPrinterResult result = await pdfPrinter.PrintAsync(pdfFilePath, cancellationToken);
            Console.WriteLine("{0} pages printed on {1}, job number {2}", result.PageCount, result.PrinterName, result.JobId);
            return result.PageCount;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("The print job was cancelled and discarded");
            return 0;
        }
    }
}
