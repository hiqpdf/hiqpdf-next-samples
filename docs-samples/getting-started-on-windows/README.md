# Getting Started with HiQPdf Next for .NET on Windows

HiQPdf Next for .NET is a library that can be integrated into any type of .NET application to create and process PDF documents.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/getting-started-on-windows.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Include HiQPdf.Next Namespace | 2 |
| `Sample2.cs` | Convert an HTML String to PDF | 8 |
| `Sample3.cs` | Convert a URL to PDF | 9 |
| `Sample4.cs` | Convert an HTML String to PDF in ASP.NET | 9 |
| `Sample5.cs` | Convert a URL to PDF in ASP.NET | 10 |

## Sample1.cs - Include HiQPdf.Next Namespace

```csharp
// add this using statement at the top of your C# file
using HiQPdf.Next;
```

## Sample2.cs - Convert an HTML String to PDF

```csharp
// Create the HTML to PDF converter object
HtmlToPdf converter = new HtmlToPdf();

// Convert the HTML code to memory
byte[] htmlToPdfData = converter.ConvertHtmlToMemory("<b>Hello World</b> from HiQPdf!", null);

// Save the PDF data to a file
System.IO.File.WriteAllBytes("html_to_memory.pdf", htmlToPdfData);
```

## Sample3.cs - Convert a URL to PDF

```csharp
// Create the HTML to PDF converter object
HtmlToPdf converter = new HtmlToPdf();

// Convert the HTML page from URL to memory
string urlToConvert = "http://www.hiqpdf.com";
byte[] urlToPdfData = converter.ConvertUrlToMemory(urlToConvert);

// Save the PDF data to a file
System.IO.File.WriteAllBytes("url_to_memory.pdf", urlToPdfData);
```

## Sample4.cs - Convert an HTML String to PDF in ASP.NET

```csharp
// Create the HTML to PDF converter object
HtmlToPdf converter = new HtmlToPdf();

// Convert the HTML code to memory
byte[] htmlToPdfData = converter.ConvertHtmlToMemory("<b>Hello World</b> from HiQPdf!", null);

FileResult fileResult = new FileContentResult(htmlToPdfData, "application/pdf");
fileResult.FileDownloadName = "html_to_pdf.pdf";
return fileResult;
```

## Sample5.cs - Convert a URL to PDF in ASP.NET

```csharp
// Create the HTML to PDF converter object
HtmlToPdf converter = new HtmlToPdf();

// Convert the HTML code to memory
string urlToConvert = "http://www.hiqpdf.com";
byte[] urlToPdfData = converter.ConvertUrlToMemory(urlToConvert);

FileResult fileResult = new FileContentResult(urlToPdfData, "application/pdf");
fileResult.FileDownloadName = "url_to_pdf.pdf";
return fileResult;
```
