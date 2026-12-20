# Getting Started with HiQPdf Next for .NET on Linux

HiQPdf Next for .NET is a library that can be integrated into any type of .NET application to create and process PDF documents.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/getting-started-on-linux.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Include HiQPdf.Next Namespace | 2 |
| `Sample2.sh` | Install Dependency Packages | 1 |
| `Sample3.sh` | Install Dependency Packages | 1 |
| `Sample4.sh` | Set Execution Permissions for HTML to PDF Converter | 1 |
| `Sample5.sh` | Set Execution Permissions for PDF Processor | 1 |
| `Sample6.cs` | Convert an HTML String to PDF | 8 |
| `Sample7.cs` | Convert a URL to PDF | 9 |
| `Sample8.cs` | Convert an HTML String to PDF in ASP.NET | 9 |
| `Sample9.cs` | Convert a URL to PDF in ASP.NET | 10 |

## Sample1.cs - Include HiQPdf.Next Namespace

```csharp
// add this using statement at the top of your C# file
using HiQPdf.Next;
```

## Sample2.sh - Install Dependency Packages

```bash
sudo apt update && sudo apt install -y libnss3 libatk-bridge2.0-0 libcairo2 libpango-1.0-0
```

## Sample3.sh - Install Dependency Packages

```bash
sudo dnf install -y nss at-spi2-atk cairo pango
```

## Sample4.sh - Set Execution Permissions for HTML to PDF Converter

```bash
chmod +x hiqpdf_runtimes/linux-x64/native/hiqpdf_loadhtml
```

## Sample5.sh - Set Execution Permissions for PDF Processor

```bash
chmod +x hiqpdf_runtimes/linux-x64/native/hiqpdf_pdfprocessor
```

## Sample6.cs - Convert an HTML String to PDF

```csharp
// Create the HTML to PDF converter object
HtmlToPdf converter = new HtmlToPdf();

// Convert the HTML code to memory
byte[] htmlToPdfData = converter.ConvertHtmlToMemory("<b>Hello World</b> from HiQPdf!", null);

// Save the PDF data to a file
System.IO.File.WriteAllBytes("html_to_memory.pdf", htmlToPdfData);
```

## Sample7.cs - Convert a URL to PDF

```csharp
// Create the HTML to PDF converter object
HtmlToPdf converter = new HtmlToPdf();

// Convert the HTML page from URL to memory
string urlToConvert = "http://www.hiqpdf.com";
byte[] urlToPdfData = converter.ConvertUrlToMemory(urlToConvert);

// Save the PDF data to a file
System.IO.File.WriteAllBytes("url_to_memory.pdf", urlToPdfData);
```

## Sample8.cs - Convert an HTML String to PDF in ASP.NET

```csharp
// Create the HTML to PDF converter object
HtmlToPdf converter = new HtmlToPdf();

// Convert the HTML code to memory
byte[] htmlToPdfData = converter.ConvertHtmlToMemory("<b>Hello World</b> from HiQPdf!", null);

FileResult fileResult = new FileContentResult(htmlToPdfData, "application/pdf");
fileResult.FileDownloadName = "html_to_pdf.pdf";
return fileResult;
```

## Sample9.cs - Convert a URL to PDF in ASP.NET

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
