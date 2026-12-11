# Convert Multiple HTML to a Single PDF

HiQPdf Next renders several HTML documents one after the other in the same PDF document with the PdfDocument.AddHtml(PdfHtmlElement) method of the HiQPdf.Next.PdfDocument class. Each HiQPdf.Next.PdfHtmlElement starts at the position given by its Y property in the current page and continues on as many new pages as it needs, so the second document can continue on the page where the first one ends, at the bottom of the LastPageRectangle reported for the first one, or start on a new page added with AddPage(PdfPageSize, PdfPageOrientation). A new page is the usual choice: a document whose background covers its pages to the bottom would otherwise share its last page with the next one. The page size, the orientation and the margins of the document apply to all the documents; the HTML to PDF converter of each element, exposed by Converter, keeps its other options.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/merge-multiple-html-to-pdf.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Demo Source Code | 211 |
