foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(1))
{
    if (annotation.Type == "Text")
    {
        // A note gets a new text and a new author
        annotation.Contents = "Approved";
        annotation.Author = "Approver";
        pdfEditor.UpdateAnnotation(annotation);
    }
    else if (annotation.Type == "Underline")
    {
        // A text markup gets a new color
        annotation.Color = PdfColor.Red;
        pdfEditor.UpdateAnnotation(annotation);
    }
}
