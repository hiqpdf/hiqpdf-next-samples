# Print PDF Documents

The PdfPrinter class prints PDF documents silently on Windows, Linux and macOS: the application chooses one of the printers installed in the system and no dialog appears. The printer, the paper, the page selection, the copy count, the duplex mode and the placement of the pages on the sheets are all set through properties. Instead of a printer, the output can also go to a file.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/print-pdf-files.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Select the Printer | 8 |
| `Sample2.cs` | What a Printer Can Do | 7 |
| `Sample3.cs` | Paper, Orientation, Color and Resolution | 4 |
| `Sample4.cs` | Pages, Copies and Two-Sided Printing | 6 |
| `Sample5.cs` | Page Scaling and Margins | 5 |
| `Sample6.cs` | Send the Output to a File | 2 |
| `Sample7.cs` | Start the Print Job | 4 |
| `Sample8.cs` | Follow and Cancel a Print Job | 19 |
| `Sample9.cs` | Code Sample - Print PDF Documents | 68 |

## Sample1.cs - Select the Printer

```csharp
foreach (PdfPrinterInfo printerInfo in PdfPrinter.GetPrinters())
{
    Console.WriteLine("{0}{1}, status {2}", printerInfo.Name,
        printerInfo.IsDefault ? " (default printer)" : "", printerInfo.Status ?? "not known");
}

PdfPrinter pdfPrinter = new PdfPrinter();
pdfPrinter.PrinterName = PdfPrinter.GetDefaultPrinterName();
```

## Sample2.cs - What a Printer Can Do

```csharp
PdfPrinterCapabilities capabilities = PdfPrinter.GetPrinterCapabilities(pdfPrinter.PrinterName);

foreach (PdfPrinterPaperSize paperSize in capabilities.PaperSizes)
    Console.WriteLine("{0}: {1} x {2} points", paperSize.Name, paperSize.Width, paperSize.Height);

foreach (PdfPrinterPaperSource paperSource in capabilities.PaperSources)
    Console.WriteLine("Source: {0}", paperSource.Name);
```

## Sample3.cs - Paper, Orientation, Color and Resolution

```csharp
pdfPrinter.PaperSize = new PdfPrinterPaperSize("A4");
pdfPrinter.Orientation = PdfPrinterOrientation.Auto;
pdfPrinter.ColorMode = PdfPrinterColorMode.Grayscale;
pdfPrinter.Resolution = 600;
```

## Sample4.cs - Pages, Copies and Two-Sided Printing

```csharp
pdfPrinter.PageRanges = "1-3,7,10-";
pdfPrinter.Copies = 2;
pdfPrinter.Collate = true;

if (capabilities.DuplexSupported)
    pdfPrinter.Duplex = PdfPrinterDuplex.LongEdge;
```

## Sample5.cs - Page Scaling and Margins

```csharp
pdfPrinter.Scaling = PdfPrinterScaling.FitToPaper;
pdfPrinter.CenterOnPaper = true;

// 18 points, a quarter of an inch, on every side of the printable area
pdfPrinter.Margins = new PdfPrinterMargins(18);
```

## Sample6.cs - Send the Output to a File

```csharp
pdfPrinter.PrinterName = "Microsoft Print to PDF";
pdfPrinter.OutputFileName = @"C:\Output\printed.pdf";
```

## Sample7.cs - Start the Print Job

```csharp
pdfPrinter.JobName = "Quarterly statement";

PdfPrinterResult result = pdfPrinter.Print("statement.pdf");
Console.WriteLine("{0} pages, {1} sheet sides, printer {2}", result.PageCount, result.SheetCount, result.PrinterName);
```

## Sample8.cs - Follow and Cancel a Print Job

```csharp
pdfPrinter.PrintPage += (sender, e) =>
{
    // On Windows, the first sheet comes from the second paper source, for example a tray with letterhead paper
    if (e.SheetNumber == 1 && capabilities.PaperSources.Length > 1)
        e.PaperSource = capabilities.PaperSources[1].Name;

    // A job of more than 200 sheet sides is cancelled
    if (e.SheetCount > 200)
        e.Cancel = true;
};

try
{
    PdfPrinterResult result = await pdfPrinter.PrintAsync(pdfBytes, cancellationToken);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Print job cancelled");
}
```

## Sample9.cs - Code Sample - Print PDF Documents

```csharp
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
```
