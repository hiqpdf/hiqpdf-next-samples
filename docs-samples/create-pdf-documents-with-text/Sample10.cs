pdfDocument.AddText(new PdfTextElement(userComment, bodyFont)
{
    // A {page_number} entered by the user is written as it is
    ReplacePagePlaceholders = false
});
