using PdfMerge pdfMerge = new PdfMerge();

// Carry the attached files of the merged documents over to the merged document
pdfMerge.KeepSourceAttachments = true;

// Title, author, viewer preferences and open action of the first document
pdfMerge.KeepFirstDocumentProperties = true;

// A value set here takes precedence over the one of the first document
pdfMerge.Properties.Subject = "Merged report";

pdfMerge.AddPdf(firstPdfBytes, null);
pdfMerge.AddPdf(secondPdfBytes, null);
byte[] mergedPdf = pdfMerge.Save();
