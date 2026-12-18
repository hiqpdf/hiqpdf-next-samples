pdfPrinter.JobName = "Quarterly statement";

PdfPrinterResult result = pdfPrinter.Print("statement.pdf");
Console.WriteLine("{0} pages, {1} sheet sides, printer {2}", result.PageCount, result.SheetCount, result.PrinterName);
