using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

foreach (PdfSignatureDetails signature in pdfEditor.GetSignatures())
{
    string signer = signature.IsDocumentTimestamp ? "document time stamp" : signature.SignerName;
    Console.WriteLine("Field {0}, {1}, time {2}, intact: {3}, whole document: {4}",
        signature.FieldName, signer, signature.TimestampTime ?? signature.SigningTime,
        signature.IsIntact, signature.CoversWholeDocument);
}
