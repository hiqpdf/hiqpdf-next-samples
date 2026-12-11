HtmlToPdf converter = new HtmlToPdf();

// Margins in points; a @page rule in the template overrides them
converter.Document.Margins = new PdfMargins(36, 36, 36, 36);

// The exact page size, the template laid out at the page width with its print style sheet;
// preferCssPageSize lets a @page { size } rule in the template decide the page size
converter.LayoutAtPageWidth(PdfPageSize.A4, PdfPageOrientation.Portrait, preferCssPageSize: true, mediaType: "print");

byte[] pdf = converter.ConvertHtmlToMemory(invoiceHtml, baseUrl);

// The same settings made one by one
converter.Document.AutoResizePdfPageWidth = false;
converter.Document.AutoResizePdfPageHeight = false;
converter.Document.PageSize = PdfPageSize.A4;
converter.MediaType = "print";
// Viewer width equal to the content width: (595 - 72) * 4 / 3 = 697 pixels
converter.BrowserWidth = 697;
converter.Document.PreferCssPageSize = true;
