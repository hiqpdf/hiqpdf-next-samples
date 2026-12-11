// Classic
HtmlToPdf converter = new HtmlToPdf();
byte[] pdf = converter.ConvertUrlToMemory(url);

// Next: the same output
HtmlToPdf converter = new HtmlToPdf();
converter.FitBrowserWindowToPage(PdfPageSize.A4, PdfPageOrientation.Portrait, 1200);
byte[] pdf = converter.ConvertUrlToMemory(url);
