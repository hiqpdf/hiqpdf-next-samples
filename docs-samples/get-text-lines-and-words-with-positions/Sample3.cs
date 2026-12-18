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
