PdfHtmlElement narrowHtmlElement = new PdfHtmlElement("<p style='font-size:12px'>Text at its CSS size</p>", null)
{
    X = 36,
    Y = crtYPos,
    Width = 200,
    // Laid out in a window 200 points wide and rendered without scaling
    LayoutAtElementWidth = true
};
