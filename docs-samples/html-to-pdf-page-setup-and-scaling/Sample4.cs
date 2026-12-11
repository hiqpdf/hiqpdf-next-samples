// The same as converter.PrintLikeChrome(PdfPageSize.Letter)
converter.Document.Margins = new PdfMargins(28);
converter.Document.PrintBackgrounds = false;
converter.LayoutAtPageWidth(PdfPageSize.Letter, PdfPageOrientation.Portrait, false, "print");
