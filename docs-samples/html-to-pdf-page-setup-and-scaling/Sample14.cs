HtmlToPdf converter = new HtmlToPdf();

// One page 227 points (80 mm) wide with 14 point (5 mm) margins, as tall as the content
converter.SinglePageOfWidth(227, 14);

byte[] pdf = converter.ConvertHtmlToMemory(receiptHtml, baseUrl);

// The same settings made one by one: 5 mm margins are 14 points
converter.Document.PageSize = new PdfPageSize(227, 227);
converter.Document.Margins = new PdfMargins(14, 14, 14, 14);
converter.Document.AutoResizePdfPageWidth = false;
converter.Document.AutoResizePdfPageHeight = true;
// the content width in pixels: (227 - 2 * 14) * 4 / 3, rounded down
converter.BrowserWidth = 265;
converter.BrowserZoom = 100;
