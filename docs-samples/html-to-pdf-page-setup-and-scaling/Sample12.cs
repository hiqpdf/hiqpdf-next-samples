HtmlToPdf converter = new HtmlToPdf();

converter.PrintLikeChrome(PdfPageSize.A4);

byte[] pdf = converter.ConvertUrlToMemory(url);

// The same settings made one by one
converter.Document.AutoResizePdfPageWidth = false;
converter.Document.PageSize = PdfPageSize.A4;
// Chrome prints with 1 cm margins, print media type and no backgrounds
converter.Document.Margins = new PdfMargins(28, 28, 28, 28);
converter.MediaType = "print";
converter.Document.PrintBackgrounds = false;
// Viewer width equal to the content width: (595 - 56) * 4 / 3, rounded down = 718 pixels
converter.BrowserWidth = 718;
