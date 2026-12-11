HtmlToPdf converter = new HtmlToPdf();

// A4 portrait page, the 1024 pixel browser window scaled to it
converter.FitBrowserWindowToPage(PdfPageSize.A4);

byte[] pdf = converter.ConvertUrlToMemory("https://www.hiqpdf.com");

// The same settings made one by one
converter.Document.AutoResizePdfPageWidth = false;
converter.Document.PageSize = PdfPageSize.A4;
converter.Document.PageOrientation = PdfPageOrientation.Portrait;
// Lay the page out at 793 / 0.7747 = 1024 pixels and draw it at 77.47 percent
converter.BrowserZoom = 77.47;
converter.BrowserWidth = 1024;
