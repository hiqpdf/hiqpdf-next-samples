using PdfRedactor pdfRedactor = new PdfRedactor(inputPdfBytes, null);

foreach (PdfTextLine line in pdfRedactor.GetTextLines(1))
{
    Console.WriteLine("({0}, {1}) {2}", line.Bounds.X, line.Bounds.Y, line.Text);

    foreach (PdfTextWord word in line.Words)
        Console.WriteLine("    {0}, {1} x {2} points", word.Text, word.Bounds.Width, word.Bounds.Height);
}
