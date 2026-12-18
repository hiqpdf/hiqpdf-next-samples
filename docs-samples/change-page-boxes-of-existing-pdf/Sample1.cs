using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

PdfRectangleF mediaBox = pdfEditor.GetPdfPageInfo(1).MediaBox;

// Display and print the first page without a 36 points border
pdfEditor.SetPageBox(1, PdfPageBox.CropBox,
    new PdfRectangleF(36, 36, mediaBox.Width - 72, mediaBox.Height - 72));

// The first page no longer has an art box
pdfEditor.SetPageBox(1, PdfPageBox.ArtBox, null);

byte[] outPdfBuffer = pdfEditor.Save();
