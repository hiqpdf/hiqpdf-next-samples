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
