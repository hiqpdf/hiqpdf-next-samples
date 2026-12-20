# Overview of HiQPdf Next for .NET

HiQPdf Next for .NET is a library that can be integrated into any type of .NET application to create and process PDF documents.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/hiqpdf-next-overview.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | HiQPdf.Next Namespace | 2 |
| `Sample2.cs` | Sample C# Code to Convert an HTML String to PDF | 8 |
| `Sample3.cs` | Sample C# Code to Convert a URL to PDF | 9 |

## Sample1.cs - HiQPdf.Next Namespace

```csharp
// Include the HiQPdf namespace at the top of your C# file
using HiQPdf.Next;
```

## Sample2.cs - Sample C# Code to Convert an HTML String to PDF

```csharp
// Create the HTML to PDF converter object
HtmlToPdf converter = new HtmlToPdf();

// Convert the HTML code to memory
byte[] htmlToPdfData = converter.ConvertHtmlToMemory("<b>Hello World</b> from HiQPdf!", null);

// Save the PDF data to a file
System.IO.File.WriteAllBytes("html_to_memory.pdf", htmlToPdfData);
```

## Sample3.cs - Sample C# Code to Convert a URL to PDF

```csharp
// Create the HTML to PDF converter object
HtmlToPdf converter = new HtmlToPdf();

// Convert the HTML page from URL to memory
string urlToConvert = "http://www.hiqpdf.com";
byte[] urlToPdfData = converter.ConvertUrlToMemory(urlToConvert);

// Save the PDF data to a file
System.IO.File.WriteAllBytes("url_to_memory.pdf", urlToPdfData);
```
