// A 210 x 99 mm page, the millimeters converted to points
const float pointsPerMillimeter = 72f / 25.4f;
PdfPageSize customPageSize = new PdfPageSize(210 * pointsPerMillimeter, 99 * pointsPerMillimeter);

pdfDocument.AddPage(customPageSize, PdfPageOrientation.Portrait);
Console.WriteLine("Page size in points: {0} x {1}", customPageSize.WidthF, customPageSize.HeightF);
