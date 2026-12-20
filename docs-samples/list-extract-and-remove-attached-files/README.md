# List, Extract and Remove Attached Files of Existing PDF

The PdfEditor class gives you the files attached to an existing PDF document, lets you read the content of each one and deletes the files that should not stay in the document. Two kinds of attached files are returned: files listed in the Attachments panel of a PDF viewer and files shown as icons on pages. A PdfEmbeddedFile object describes each file.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/list-extract-and-remove-attached-files.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Get the Attached Files | 8 |
| `Sample2.cs` | Read the Content of a File | 9 |
| `Sample3.cs` | Delete a File | 7 |
| `Sample4.cs` | Code Sample - Save and Delete the Attached Files of a PDF | 38 |

## Sample1.cs - Get the Attached Files

```csharp
using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    Console.WriteLine("{0}, MIME type {1}, relationship {2}, Attachments panel: {3}, page: {4}",
        embeddedFile.FileName, embeddedFile.MimeType, embeddedFile.Relationship,
        embeddedFile.InAttachmentsPanel, embeddedFile.PageNumber);
}
```

## Sample2.cs - Read the Content of a File

```csharp
foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    // Only the name part, without a folder that the document might give
    string targetPath = Path.Combine(targetFolder, Path.GetFileName(embeddedFile.FileName));
    embeddedFile.SaveToFile(targetPath);

    // The same content as a byte array
    byte[] fileData = embeddedFile.GetData();
}
```

## Sample3.cs - Delete a File

```csharp
foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    if (string.Equals(Path.GetExtension(embeddedFile.FileName), ".exe", StringComparison.OrdinalIgnoreCase))
        pdfEditor.RemoveEmbeddedFile(embeddedFile);
}

byte[] outPdfBuffer = pdfEditor.Save();
```

## Sample4.cs - Code Sample - Save and Delete the Attached Files of a PDF

```csharp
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
```
