# Get the Text Lines and Words of PDF Pages with Their Positions

PdfRedactor.GetTextLines(Int32) of the PdfRedactor class splits the text of one page of an existing PDF into lines, ordered for reading, and reports where each line and each of its words sits on the page. Typical uses are overlaying the text on images of the pages, finding where a value is printed on a form or an invoice, and picking the areas to redact as in the Redact Areas and Pages of PDF topic.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/get-text-lines-and-words-with-positions.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Read the Lines of a Page | 9 |
| `Sample2.cs` | Lines Written at an Angle | 2 |
| `Sample3.cs` | Code Sample - Find the Positions of Words in a PDF Document | 38 |

## Sample1.cs - Read the Lines of a Page

```csharp
using PdfRedactor pdfRedactor = new PdfRedactor(inputPdfBytes, null);

foreach (PdfTextLine line in pdfRedactor.GetTextLines(1))
{
    Console.WriteLine("({0}, {1}) {2}", line.Bounds.X, line.Bounds.Y, line.Text);

    foreach (PdfTextWord word in line.Words)
        Console.WriteLine("    {0}, {1} x {2} points", word.Text, word.Bounds.Width, word.Bounds.Height);
}
```

## Sample2.cs - Lines Written at an Angle

```csharp
PdfQuadF quad = line.Quad;
Console.WriteLine("Top edge from ({0}, {1}) to ({2}, {3})", quad.TopLeft.X, quad.TopLeft.Y, quad.TopRight.X, quad.TopRight.Y);
```

## Sample3.cs - Code Sample - Find the Positions of Words in a PDF Document

```csharp
using System;
using System.Collections.Generic;

using HiQPdf.Next;

public static class TextLinesAndWordsSample
{
    // Writes the text lines of every page and returns the rectangles of the words equal to the given word
    public static List<PdfRectangleF> GetWordRectangles(string inputPdfPath, string password, string searchedWord)
    {
        // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
        // Licensing.SerialNumber = "your-serial-number";

        List<PdfRectangleF> wordRectangles = new List<PdfRectangleF>();

        using PdfRedactor pdfRedactor = new PdfRedactor(inputPdfPath, password);

        for (int pageNumber = 1; pageNumber <= pdfRedactor.PageCount; pageNumber++)
        {
            // The lines in reading order, or an empty list for a page without text
            List<PdfTextLine> lines = pdfRedactor.GetTextLines(pageNumber);

            foreach (PdfTextLine line in lines)
            {
                // Points, with the origin at the upper left corner of the page as a viewer shows it
                Console.WriteLine("Page {0}, ({1:0.##}, {2:0.##}): {3}", line.PageNumber, line.Bounds.X, line.Bounds.Y, line.Text);

                foreach (PdfTextWord word in line.Words)
                {
                    if (string.Equals(word.Text, searchedWord, StringComparison.OrdinalIgnoreCase))
                        wordRectangles.Add(word.Bounds);
                }
            }
        }

        return wordRectangles;
    }
}
```
