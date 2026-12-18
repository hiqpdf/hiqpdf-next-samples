// The source document from a byte array, the PDF/A document returned in memory
byte[] pdfABytes = pdfStandardConverter.Convert(inputPdfBytes, null);

// The source document from a file, the PDF/A document saved to another file
pdfStandardConverter.ConvertToFile("contract.pdf", "contract-pdfa.pdf", "open-password");
