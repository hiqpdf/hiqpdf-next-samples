using System;

using HiQPdf.Next;

public static class PageBoxesSample
{
    // Gives every page a trim box 18 points inside the media box and a bleed box 9 points around
    // the trim box, then writes the media box size of the first page and saves the document
    public static void SetPrintBoxes(string inputPdfPath, string outputPdfPath)
    {
        // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
        // Licensing.SerialNumber = "your-serial-number";

        const float trimMargin = 18;
        const float bleed = 9;

        using PdfEditor pdfEditor = new PdfEditor(inputPdfPath, null);

        for (int pageNumber = 1; pageNumber <= pdfEditor.PageCount; pageNumber++)
        {
            // In points, from the top left corner of the media box, without the page rotation
            PdfRectangleF mediaBox = pdfEditor.GetPdfPageInfo(pageNumber).MediaBox;

            PdfRectangleF trimBox = new PdfRectangleF(trimMargin, trimMargin,
                mediaBox.Width - 2 * trimMargin, mediaBox.Height - 2 * trimMargin);

            PdfRectangleF bleedBox = new PdfRectangleF(trimMargin - bleed, trimMargin - bleed,
                trimBox.Width + 2 * bleed, trimBox.Height + 2 * bleed);

            pdfEditor.SetPageBox(pageNumber, PdfPageBox.TrimBox, trimBox);
            pdfEditor.SetPageBox(pageNumber, PdfPageBox.BleedBox, bleedBox);
        }

        PdfPageInfo firstPage = pdfEditor.GetPdfPageInfo(1);
        Console.WriteLine("Media box of the first page: {0} x {1} points", firstPage.MediaBox.Width, firstPage.MediaBox.Height);

        pdfEditor.SaveToFile(outputPdfPath);
    }
}
