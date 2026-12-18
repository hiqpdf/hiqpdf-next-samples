using PdfRedactor pdfRedactor = new PdfRedactor(inputPdfBytes, null);

List<PdfTextMatch> matches = await pdfRedactor.FindTextAsync("total amount", false, true, cancellationToken);
foreach (PdfTextMatch match in matches)
    Console.WriteLine("Page {0}: {1}", match.PageNumber, match.Text);
