foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    // Only the name part, without a folder that the document might give
    string targetPath = Path.Combine(targetFolder, Path.GetFileName(embeddedFile.FileName));
    embeddedFile.SaveToFile(targetPath);

    // The same content as a byte array
    byte[] fileData = embeddedFile.GetData();
}
