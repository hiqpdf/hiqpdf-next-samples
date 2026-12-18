using System;
using System.IO;

using HiQPdf.Next;

public static class AttachedFilesSample
{
    // Writes the files attached to a PDF document to a folder, deletes them from the document
    // and saves the document to another file
    public static void MoveAttachedFilesToFolder(string inputPdfPath, string targetFolder, string outputPdfPath)
    {
        // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
        // Licensing.SerialNumber = "your-serial-number";

        Directory.CreateDirectory(targetFolder);

        using PdfEditor pdfEditor = new PdfEditor(inputPdfPath, null);

        // The files of the Attachments panel and the files shown as icons on the pages
        PdfEmbeddedFile[] embeddedFiles = pdfEditor.GetEmbeddedFiles();
        Console.WriteLine("{0} attached files found", embeddedFiles.Length);

        foreach (PdfEmbeddedFile embeddedFile in embeddedFiles)
        {
            Console.WriteLine("{0}: {1}, {2}, page {3}", embeddedFile.FileName,
                embeddedFile.Description ?? "without description", embeddedFile.MimeType ?? "without MIME type",
                embeddedFile.PageNumber);

            // The content is read before the document is saved, using only the name part of the file name
            embeddedFile.SaveToFile(Path.Combine(targetFolder, Path.GetFileName(embeddedFile.FileName)));

            // Deleted from the Attachments panel and from the pages
            pdfEditor.RemoveEmbeddedFile(embeddedFile);
        }

        pdfEditor.SaveToFile(outputPdfPath);
    }
}
