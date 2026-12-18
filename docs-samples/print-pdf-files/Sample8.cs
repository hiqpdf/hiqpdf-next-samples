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
