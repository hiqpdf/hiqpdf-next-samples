PdfTextElement t = new PdfTextElement("Visit hiqpdf.com", linkFont) { X = 0, Y = crtYPos };
var info = pdfDocument.AddText(t);
var b = info.LastPageRectangle.Bounds;

PdfLinkAnnotation link = PdfLinkAnnotation.FromUrl(
    url: "https://www.hiqpdf.com",
    pageNumber: 1,
    x: b.X, y: b.Y, width: b.Width, height: b.Height);
link.Description = "HiQPdf homepage";
link.BorderStyle = PdfLinkBorderStyle.None;

pdfDocument.AddLinkAnnotation(link);
