HtmlToPdf converter = new HtmlToPdf();

// The page width follows the browser width, the page height follows the content
converter.PageWidthFromBrowserWindow(1024, singlePage: true);

byte[] pdf = converter.ConvertUrlToMemory(url);

// The same settings made one by one
converter.BrowserWidth = 1024;
converter.Document.AutoResizePdfPageWidth = true;
converter.Document.AutoResizePdfPageHeight = true;
