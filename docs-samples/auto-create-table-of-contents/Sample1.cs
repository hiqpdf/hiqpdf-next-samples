// create the HTML to PDF converter
HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

// set if a table of contents is automatically created in the PDF document from HTML heading tags
htmlToPdfConverter.Document.GenerateTableOfContents = true;
