PdfOptimizationResult result = pdfOptimizer.Result;

long savedBytes = result.OriginalSize - result.OptimizedSize;
long savedPercent = result.OriginalSize > 0 ? savedBytes * 100 / result.OriginalSize : 0;
Console.WriteLine("Saved {0} bytes ({1}%)", savedBytes, savedPercent);
