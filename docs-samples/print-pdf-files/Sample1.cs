foreach (PdfPrinterInfo printerInfo in PdfPrinter.GetPrinters())
{
    Console.WriteLine("{0}{1}, status {2}", printerInfo.Name,
        printerInfo.IsDefault ? " (default printer)" : "", printerInfo.Status ?? "not known");
}

PdfPrinter pdfPrinter = new PdfPrinter();
pdfPrinter.PrinterName = PdfPrinter.GetDefaultPrinterName();
