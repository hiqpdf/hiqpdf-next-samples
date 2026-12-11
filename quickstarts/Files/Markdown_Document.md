# HiQPdf Next Library for .NET (Windows x64)

[![HiQPdf Next Library Logo](https://raw.githubusercontent.com/hiqpdf/hiqpdf-files/main/next/hiqpdf-next-pdf-library-logo.png)](https://www.hiqpdf.com/hiqpdf-next-dotnet)

[HiQPdf Next for .NET](https://www.hiqpdf.com/hiqpdf-next-dotnet) |
[HiQPdf Next HTML to PDF for .NET](https://www.hiqpdf.com/hiqpdf-next-html-to-pdf-dotnet) |
[HiQPdf Software](https://www.hiqpdf.com) |
[Free Trial](https://www.hiqpdf.com/downloads) |
[Licensing](https://www.hiqpdf.com/purchase) |
[Support](https://www.hiqpdf.com/contact)

## Overview

HiQPdf Next for .NET can be integrated into your applications to create, edit and merge PDF documents, convert HTML to PDF or images, convert Word, Excel, RTF and Markdown to PDF, extract text and images from PDFs, search text in PDFs and convert PDF pages to images.

The library targets .NET Standard 2.0 and can be used in .NET Core and .NET Framework applications deployed on Windows, Linux and macOS, including Azure, AWS, Google Cloud, Docker and Kubernetes.

## Package structure

HiQPdf Next for .NET has a modular architecture, with separate NuGet packages for each major component to prevent unnecessary files from being included in your applications.

This metapackage references all HiQPdf Next for .NET packages required to run on Windows x64 platforms.

It installs the Windows x64 runtime. For Windows ARM64, the additional package [HiQPdf.Next.Windows.Arm64](https://www.nuget.org/packages/HiQPdf.Next.Windows.Arm64) can be referenced on its own or alongside this package.

For Linux x64, Linux ARM64 and macOS ARM64, the packages [HiQPdf.Next.Linux](https://www.nuget.org/packages/HiQPdf.Next.Linux), [HiQPdf.Next.Linux.Arm64](https://www.nuget.org/packages/HiQPdf.Next.Linux.Arm64) and [HiQPdf.Next.MacOS](https://www.nuget.org/packages/HiQPdf.Next.MacOS) can be referenced on their own or alongside this package.

## Compatibility

The compatibility list of this package includes the following platforms:

* Windows 10, 11 and Windows Server 2016 to 2025 (x64)
* .NET 11.0, 10.0, 9.0, 8.0, 7.0, 6.0 and .NET Standard 2.0
* .NET Framework 4.6.2 to 4.8.1
* Azure App Service and Azure Functions for Windows
* AWS Elastic Beanstalk for Windows
* Windows Virtual Machines
* Docker containers for Windows
* Web, Console and Desktop applications

## Cloud deployment

The online documentation has a publish guide for each platform, with the complete steps and the settings the library needs:

* **Azure**: [Azure App Service on Windows](https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/publish-to-azure-app-service-windows.htm) and [Azure Functions on Windows](https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/publish-to-azure-function-windows.htm)
* **AWS**: [AWS Elastic Beanstalk on Windows](https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/publish-to-aws-elastic-beanstalk-windows.htm)
* **Containers**: [Docker on Windows](https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/publish-to-docker-on-windows.htm)

## Main Features

* Create, edit and merge PDF documents
* Create PDF/UA and PDF/A compliant documents
* Apply HTML stamps, headers and footers to PDFs
* Redact text, personal data, areas and pages of PDF documents
* Tag existing PDF documents for accessibility (PDF/UA-1 and PDF/UA-2)
* Create Factur-X, ZUGFeRD and XRechnung electronic invoices
* Generate password-protected and digitally signed PDFs
* Convert HTML with CSS, web fonts and JavaScript to PDF
* Generate PDF/UA and PDF/A compliant documents from HTML
* Convert HTML to JPEG, PNG and WebP images
* Convert HTML to Markdown
* Convert SVG to PDF
* Convert Word DOCX to PDF
* Convert Excel XLSX to PDF
* Convert RTF to PDF
* Convert Markdown to PDF
* Convert Word DOCX, Excel XLSX and RTF to Markdown
* Convert PDF to text
* Convert PDF to Markdown
* Search text in PDF documents
* Convert PDF pages to images
* Extract images from PDF pages

## Installation

Install the package using your preferred NuGet package manager or with the .NET CLI:

```
dotnet add package HiQPdf.Next.Windows
```

On Windows platforms, the HiQPdf Next runtime does not require the installation of additional dependencies.

## Related packages

### Full library metapackages

* [HiQPdf.Next](https://www.nuget.org/packages/HiQPdf.Next) (Multi-platform)
* [HiQPdf.Next.Windows](https://www.nuget.org/packages/HiQPdf.Next.Windows) (Windows x64)
* [HiQPdf.Next.Windows.Arm64](https://www.nuget.org/packages/HiQPdf.Next.Windows.Arm64) (Windows ARM64)
* [HiQPdf.Next.Linux](https://www.nuget.org/packages/HiQPdf.Next.Linux) (Linux x64)
* [HiQPdf.Next.Linux.Arm64](https://www.nuget.org/packages/HiQPdf.Next.Linux.Arm64) (Linux ARM64)
* [HiQPdf.Next.MacOS](https://www.nuget.org/packages/HiQPdf.Next.MacOS) (macOS ARM64)

### Other HiQPdf.Next component packages

* [HiQPdf.Next.Core](https://www.nuget.org/packages/HiQPdf.Next.Core): Core PDF API (create, edit, merge and secure PDF documents)
* [HiQPdf.Next.HtmlToPdf](https://www.nuget.org/packages/HiQPdf.Next.HtmlToPdf): HTML to PDF
* [HiQPdf.Next.WordToPdf](https://www.nuget.org/packages/HiQPdf.Next.WordToPdf): Word to PDF and Markdown
* [HiQPdf.Next.ExcelToPdf](https://www.nuget.org/packages/HiQPdf.Next.ExcelToPdf): Excel to PDF and Markdown
* [HiQPdf.Next.RtfToPdf](https://www.nuget.org/packages/HiQPdf.Next.RtfToPdf): RTF to PDF and Markdown
* [HiQPdf.Next.MarkdownToPdf](https://www.nuget.org/packages/HiQPdf.Next.MarkdownToPdf): Markdown to PDF
* [HiQPdf.Next.PdfProcessor](https://www.nuget.org/packages/HiQPdf.Next.PdfProcessor): PDF Processor (PDF to text, PDF to images, extract images)

## HiQPdf.Next namespace

All components of the HiQPdf Next for .NET library share the same namespace **HiQPdf.Next** and can be used together in the same application.

To use the library in your own code, add the following using directive at the top of your C# source file:

```csharp
using HiQPdf.Next;
```

## Getting Started

For documentation and code samples, please visit:
[https://www.hiqpdf.com/hiqpdf-next-dotnet](https://www.hiqpdf.com/hiqpdf-next-dotnet)

You can copy the C# code lines from the section below to create a PDF document from a web page or from an HTML string and save the resulting PDF to a memory buffer for further processing, to a PDF file or send it to the browser for download in ASP.NET applications.

### C# Code Samples

To convert an HTML string or a URL to a PDF file you can use the C# code below.

```csharp
// Create the HTML to PDF converter object
HtmlToPdf converter = new HtmlToPdf();

// Convert the HTML code to a PDF file
converter.ConvertHtmlToFile("<b>Hello World</b> from HiQPdf !", null, "html_to_file.pdf");

// Create a new converter object for each conversion
converter = new HtmlToPdf();

// Convert the HTML page from URL to a PDF file
string urlToConvert = "https://www.hiqpdf.com";
converter.ConvertUrlToFile(urlToConvert, "url_to_file.pdf");
```

To convert an HTML string or a URL to a PDF document in a memory buffer and then save it to a file you can use the C# code below.

```csharp
// Create the HTML to PDF converter object
HtmlToPdf converter = new HtmlToPdf();

// Convert the HTML code to memory
byte[] htmlToPdfData = converter.ConvertHtmlToMemory("<b>Hello World</b> from HiQPdf !", null);

// Save the PDF data to a file
System.IO.File.WriteAllBytes("html_to_memory.pdf", htmlToPdfData);

// Create a new converter object for each conversion
converter = new HtmlToPdf();

// Convert the HTML page from URL to memory
string urlToConvert = "https://www.hiqpdf.com";
byte[] urlToPdfData = converter.ConvertUrlToMemory(urlToConvert);

// Save the PDF data to a file
System.IO.File.WriteAllBytes("url_to_memory.pdf", urlToPdfData);
```

To convert in your ASP.NET Core applications an HTML string or a URL to a PDF document in a memory buffer and then send it for download to the browser you can use the C# code below.

```csharp
// Create the HTML to PDF converter object
HtmlToPdf converter = new HtmlToPdf();

// Convert the HTML code to memory
byte[] htmlToPdfData = converter.ConvertHtmlToMemory("<b>Hello World</b> from HiQPdf !", null);

FileResult fileResult = new FileContentResult(htmlToPdfData, "application/pdf");
fileResult.FileDownloadName = "html_to_pdf.pdf";
return fileResult;
```

## Free Trial

You can download the HiQPdf Next for .NET evaluation package from [HiQPdf Downloads](https://www.hiqpdf.com/downloads) page of the website.

The evaluation package contains a demo ASP.NET application with full C# code for all features of the library.

You can evaluate the library for free as long as it is needed to ensure that the solution fits your application needs.

## Licensing

The HiQPdf Software licenses are perpetual which means they never expire for a version of the product and include free maintenance for the first year. You can find [more details about licensing](https://www.hiqpdf.com/purchase) on the website.

Set the serial number once, before the first conversion:

```csharp
HiQPdf.Next.Licensing.SerialNumber = "your-serial-number";
```

Without a serial number the library runs in demo mode.

## Support

For technical and sales questions or for general inquiries about our software and company you can contact us using the email addresses from the [contact page](https://www.hiqpdf.com/contact) of the website.
