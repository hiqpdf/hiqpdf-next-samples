// A4 landscape in the default layout, with margins set after the call:
// the zoom is computed for the landscape page and the margins
converter.FitBrowserWindowToPage(PdfPageSize.A4);
converter.Document.PageOrientation = PdfPageOrientation.Landscape;
converter.Document.Margins = new PdfMargins(36, 36, 0, 0);

// Setting the zoom ends the automatic layout: the page is laid out for zoom 90, whatever its size
converter.BrowserZoom = 90;
