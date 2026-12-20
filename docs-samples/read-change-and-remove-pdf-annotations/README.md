# Read, Change and Remove Annotations of Existing PDF

With the PdfEditor class you can read the annotations placed on the pages of an existing PDF, such as notes, links, text markup and drawings, set the text, author, subject, color and visibility of each one and delete the ones you no longer need. Every annotation found is returned as a PdfAnnotationInfo object. Form fields are not handled by these methods; read and fill them through PdfEditor.Form, as explained in the Fill, Flatten and Edit PDF Forms topic.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/read-change-and-remove-pdf-annotations.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | List the Annotations of a Page | 8 |
| `Sample2.cs` | Change an Annotation | 16 |
| `Sample3.cs` | Delete an Annotation | 7 |
| `Sample4.cs` | Code Sample - Read, Change and Remove PDF Annotations | 54 |

## Sample1.cs - List the Annotations of a Page

```csharp
using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

for (int pageNumber = 1; pageNumber <= pdfEditor.PageCount; pageNumber++)
{
    foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(pageNumber))
        Console.WriteLine("Page {0}, {1} at ({2}, {3}): {4}", annotation.PageNumber, annotation.Type,
            annotation.Bounds.X, annotation.Bounds.Y, annotation.Contents);
}
```

## Sample2.cs - Change an Annotation

```csharp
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
```

## Sample3.cs - Delete an Annotation

```csharp
foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(2))
{
    if (annotation.Type == "Stamp")
        pdfEditor.RemoveAnnotation(annotation);
}

byte[] outPdfBuffer = pdfEditor.Save();
```

## Sample4.cs - Code Sample - Read, Change and Remove PDF Annotations

```csharp
using System;
using System.IO;

using HiQPdf.Next;

public static class PdfAnnotationsSample
{
    // Writes the annotations of a document, marks its notes as reviewed, colors its highlights yellow,
    // deletes its free hand drawings and saves the document to another file
    public static void ReviewAnnotations(string inputPdfPath, string outputPdfPath, string password)
    {
        // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
        // Licensing.SerialNumber = "your-serial-number";

        using PdfEditor pdfEditor = new PdfEditor(inputPdfPath, password);

        for (int pageNumber = 1; pageNumber <= pdfEditor.PageCount; pageNumber++)
        {
            // The annotations of the page when the document was opened, without the form fields
            PdfAnnotationInfo[] annotations = pdfEditor.GetAnnotations(pageNumber);

            foreach (PdfAnnotationInfo annotation in annotations)
            {
                Console.WriteLine("Page {0}: {1} at ({2}, {3}), {4} x {5} points, author {6}: {7}",
                    annotation.PageNumber, annotation.Type,
                    annotation.Bounds.X, annotation.Bounds.Y, annotation.Bounds.Width, annotation.Bounds.Height,
                    annotation.Author, annotation.Contents);

                switch (annotation.Type)
                {
                    case "Text":
                        // A note gets a new text and a new author
                        annotation.Contents = "Reviewed: " + annotation.Contents;
                        annotation.Author = "Reviewer";
                        pdfEditor.UpdateAnnotation(annotation);
                        break;

                    case "Highlight":
                        // A text markup gets a new color
                        annotation.Color = PdfColor.Yellow;
                        pdfEditor.UpdateAnnotation(annotation);
                        break;

                    case "Ink":
                        // The pop-up window and the replies are deleted with the annotation
                        pdfEditor.RemoveAnnotation(annotation);
                        break;
                }
            }
        }

        pdfEditor.SaveToFile(outputPdfPath);
    }
}
```
