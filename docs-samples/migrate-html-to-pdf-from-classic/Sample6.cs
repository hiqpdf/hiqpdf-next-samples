// Classic
converter.Document.Header.Enabled = true;
converter.Document.Header.Height = 50;
converter.Document.Header.Layout(new PdfHtmlWithPlaceHolders(0, 0,
    "<b>Report</b> Page {CrtPage} of {PageCount}", null));

// Next
converter.Document.PdfHtmlHeader.Html = "<b>Report</b> Page {page_number} of {total_pages}";
converter.Document.PdfHtmlHeader.Height = 50;
