# Migrate HTML to PDF Page Setup and Headers from HiQPdf Classic

HiQPdf Next keeps the names of the HiQPdf Classic converter where the meaning is the same: the HtmlToPdf class, the BrowserWidth, BrowserHeight, BrowserZoom and MediaType properties, the Document property with the page size, orientation and margins and the ConvertUrlToMemory and ConvertHtmlToMemory methods. Code that only sets these options compiles and runs with small changes. The two areas that work differently are the way the content is fitted on the page and the headers and footers, described in this topic. The namespace, package and serial number changes are covered in the Classic to Next migration guide on the website.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/migrate-html-to-pdf-from-classic.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Keeping the Classic Code: the Platform Packages | 2 |
| `Sample2.cs` | Keeping the Classic Code: the Platform Packages | 8 |
| `Sample3.cs` | Page Setup Code: Classic and Next Side by Side | 8 |
| `Sample4.cs` | Page Setup Code: Classic and Next Side by Side | 6 |
| `Sample5.cs` | Page Setup Code: Classic and Next Side by Side | 5 |
| `Sample6.cs` | Headers and Footers | 9 |
