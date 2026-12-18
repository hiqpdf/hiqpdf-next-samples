PdfStandardConverter pdfStandardConverter = new PdfStandardConverter();

// PDF/A-3b keeps the attached files; PDF/A-2b is used when the property is not set
pdfStandardConverter.PdfStandard = PdfStandard.PdfA3b;
