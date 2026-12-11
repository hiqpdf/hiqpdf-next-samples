HtmlToPdf converter = new HtmlToPdf();

// The page width follows a 1000 pixel window: 1000 * 0.75 = 750 points
converter.PageWidthFromBrowserWindow(1000);

// A4 height for each page; PageWidthFromBrowserWindow(1000, singlePage: true) gives one page instead
converter.Document.PageSize = PdfPageSize.A4;

byte[] pdf = converter.ConvertUrlToMemory(url);

// The same settings made one by one
converter.Document.AutoResizePdfPageWidth = true;
converter.BrowserWidth = 1000;
