HtmlToPdf converter = new HtmlToPdf();

// A phone window of 412 pixels enlarged to an A4 page
converter.FitBrowserWindowToPage(PdfPageSize.A4, PdfPageOrientation.Portrait, 412);

byte[] pdf = converter.ConvertUrlToMemory(url);

// The same settings made one by one
converter.Document.AutoResizePdfPageWidth = false;
converter.Document.PageSize = PdfPageSize.A4;
// Lay the page out at 793 / 1.9256 = 412 pixels and draw it at 192.56 percent
converter.BrowserZoom = 192.56;
converter.BrowserWidth = 412;
