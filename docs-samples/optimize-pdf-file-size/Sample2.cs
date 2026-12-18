// Byte array in, byte array out
byte[] optimizedPdfBytes = pdfOptimizer.Optimize(inputPdfBytes, null);

// File in, file out
pdfOptimizer.OptimizeToFile("merged.pdf", "merged-optimized.pdf", null);
