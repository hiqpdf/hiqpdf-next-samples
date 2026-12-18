using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    Console.WriteLine("{0}, MIME type {1}, relationship {2}, Attachments panel: {3}, page: {4}",
        embeddedFile.FileName, embeddedFile.MimeType, embeddedFile.Relationship,
        embeddedFile.InAttachmentsPanel, embeddedFile.PageNumber);
}
