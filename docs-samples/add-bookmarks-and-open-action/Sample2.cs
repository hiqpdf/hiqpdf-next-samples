// The viewer opens the document at the second page, fitted to the window width
htmlToPdfConverter.Document.OpenAction = new PdfGoToPageAction(2, PdfLinkPageLocation.FitWidth(0));
