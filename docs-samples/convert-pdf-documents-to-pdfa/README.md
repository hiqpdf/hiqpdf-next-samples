# Convert Existing PDF to PDF/A

Use the PdfStandardConverter class when a PDF document you already have must be stored as PDF/A. The class reads the document and writes a new one that declares PDF/A conformance, carries an output color profile and has all its fonts inside the file. Fonts missing from the source file are taken from the fonts installed on the computer that runs the conversion, annotations that had no appearance are given one and a PDF 2.0 source is saved as PDF 1.7. Accessible documents keep their tags.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/convert-pdf-documents-to-pdfa.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Select the PDF/A Level | 4 |
| `Sample2.cs` | Run the Conversion | 5 |
| `Sample3.cs` | Inspect the Conversion Report | 12 |
| `Sample4.cs` | Code Sample - Convert Existing PDF to PDF/A | 162 |
