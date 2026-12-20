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

## Sample1.sh - Keeping the Classic Code: the Platform Packages

```bash
dotnet remove package HiQPdf
dotnet add package HiQPdf.Windows
```

## Sample2.cs - Keeping the Classic Code: the Platform Packages

```csharp
using HiQPdf;

HtmlToPdf converter = new HtmlToPdf();
converter.SerialNumber = "your-serial-number";
converter.NextConverterCreated += next =>
    next.Document.PdfStandard = HiQPdf.Next.PdfStandard.PdfUa1;

byte[] pdf = converter.ConvertUrlToMemory(url);
```

## Sample3.cs - Page Setup Code: Classic and Next Side by Side

```csharp
// Classic
HtmlToPdf converter = new HtmlToPdf();
byte[] pdf = converter.ConvertUrlToMemory(url);

// Next: the same output
HtmlToPdf converter = new HtmlToPdf();
converter.FitBrowserWindowToPage(PdfPageSize.A4, PdfPageOrientation.Portrait, 1200);
byte[] pdf = converter.ConvertUrlToMemory(url);
```

## Sample4.cs - Page Setup Code: Classic and Next Side by Side

```csharp
// Classic
converter.Document.FitPageWidth = false;
converter.Document.ResizePageWidth = true;

// Next
converter.PageWidthFromBrowserWindow(1200);
```

## Sample5.cs - Page Setup Code: Classic and Next Side by Side

```csharp
// Classic
converter.Document.PostCardMode = true;

// Next
converter.PageWidthFromBrowserWindow(1200, singlePage: true);
```

## Sample6.cs - Headers and Footers

```csharp
// Classic
converter.Document.Header.Enabled = true;
converter.Document.Header.Height = 50;
converter.Document.Header.Layout(new PdfHtmlWithPlaceHolders(0, 0,
    "<b>Report</b> Page {CrtPage} of {PageCount}", null));

// Next
converter.Document.PdfHtmlHeader.Html = "<b>Report</b> Page {page_number} of {total_pages}";
converter.Document.PdfHtmlHeader.Height = 50;
```
