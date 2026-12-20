# HiQPdf Next for .NET: samples you can build and run

[![NuGet](https://img.shields.io/nuget/v/HiQPdf.Next?label=HiQPdf.Next&logo=nuget)](https://www.nuget.org/packages/HiQPdf.Next)
[![build](https://github.com/hiqpdf/hiqpdf-next-samples/actions/workflows/build.yml/badge.svg)](https://github.com/hiqpdf/hiqpdf-next-samples/actions/workflows/build.yml)
[![Documentation](https://img.shields.io/badge/docs-hiqpdf.com-0A7B83)](https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/)

[HiQPdf Next](https://www.hiqpdf.com/hiqpdf-next-dotnet) is a .NET library that converts HTML, Word, Excel, RTF and Markdown to PDF, creates and edits PDF documents, and reads them back as text, images or Markdown. It runs on Windows, Linux and macOS, on x64 and ARM64.

This repository holds C# code for it in five forms:

- **`quickstarts/`**: 39 short console samples. Each one shows a single feature, takes no arguments and writes its result to a folder.
- **`docs-samples/`**: the 654 code samples of 122 documentation topics, saved as files. Use them when you need the exact code of a topic.
- **`demo/`**: the ASP.NET Core demo application that runs online at hiqpdf.com, with the code of every page, and a console demo that converts a URL to PDF.
- **`classic-demo/`**: the ASP.NET Core demo of HiQPdf Classic, running its Classic code on the Next engine.
- **`migration/`**: `DinkToPdfAdapter.cs`, a source file that lets DinkToPdf code run on HiQPdf Next as it is.

All the code targets HiQPdf Next 19.4 and the `HiQPdf.Next` namespace.

## Try it in two commands

```bash
git clone https://github.com/hiqpdf/hiqpdf-next-samples
cd hiqpdf-next-samples/quickstarts
dotnet run --project Quickstarts_Windows.csproj -- HtmlToPdf.Basic https://www.hiqpdf.com
```

The PDF is written to the `output` folder next to the executable. Run the project with no sample name to list the samples. You need the .NET 10 SDK; the NuGet package brings the rendering engine, so nothing else has to be installed on Windows and macOS. Linux needs four system packages, listed in [Getting Started on Linux](docs-samples/getting-started-on-linux).

## Pick the project of your platform

The `quickstarts` folder has one set of source files and seven project files. Each project references the NuGet package of one platform and keeps its own `bin` and `obj` subfolder.

| Project | NuGet package | Runs on |
|---|---|---|
| `Quickstarts_Windows.csproj` | `HiQPdf.Next.Windows` | Windows x64 |
| `Quickstarts_Windows.Arm64.csproj` | `HiQPdf.Next.Windows.Arm64` | Windows ARM64 |
| `Quickstarts_Linux.csproj` | `HiQPdf.Next.Linux` | Linux x64 |
| `Quickstarts_Linux.Arm64.csproj` | `HiQPdf.Next.Linux.Arm64` | Linux ARM64 |
| `Quickstarts_MacOS.csproj` | `HiQPdf.Next.MacOS` | macOS on Apple Silicon |
| `Quickstarts_MultiPlatform.csproj` | `HiQPdf.Next` | Windows x64 and Linux x64, one build for both |
| `Quickstarts_MultiPlatform.Arm64.csproj` | `HiQPdf.Next.Windows.Arm64` and `HiQPdf.Next.Linux.Arm64` | Windows ARM64 and Linux ARM64, one build for both |

For Visual Studio the root of the repository has a solution for each of these platforms, named `HiQPdf.Next.Samples.<Platform>.sln`, for example `HiQPdf.Next.Samples.Windows.sln` or `HiQPdf.Next.Samples.Linux.Arm64.sln`. A solution groups four .NET 10 projects of its platform: the quickstarts, the ASP.NET Core demo, the console demo and the Classic demo on the Next engine.

The `build` workflow compiles the seven solutions on Windows, Linux and macOS runners at every push.

## The serial number

The samples read the serial number from the `HIQPDF_SERIAL_NUMBER` environment variable and assign it to `Licensing.SerialNumber` before the first conversion. Leave the variable unset to evaluate: the library then runs in demo mode and stamps the documents it creates. The quickstarts and the documentation samples contain no serial number. The demo applications are the ones from the download archives and keep the serial number assignments they have there; the README of each demo folder says where they are.

## The quickstarts

Every sample is one file in `quickstarts/Samples`. The name in the first column is the argument of `dotnet run`. An optional second argument replaces the input: a URL or a file of your own.

| Name | Shows how to |
|---|---|
| [`HtmlToPdf.Basic`](quickstarts/Samples/HtmlToPdf.Basic.cs) | convert a web page by URL and an HTML string to PDF |
| [`HtmlToPdf.PageSetup`](quickstarts/Samples/HtmlToPdf.PageSetup.cs) | choose a page layout: the browser window fitted to A4, an HTML template at the page width, the Chrome print layout, a receipt on a single page, a page as wide as the window |
| [`HtmlToPdf.HeadersFooters`](quickstarts/Samples/HtmlToPdf.HeadersFooters.cs) | add a header and a footer written in HTML, with page numbers |
| [`HtmlToPdf.DynamicContent`](quickstarts/Samples/HtmlToPdf.DynamicContent.cs) | convert a page that builds its content with JavaScript: a fixed wait, a wait for an element, a start signal sent by the page |
| [`HtmlToPdf.RenderingModes`](quickstarts/Samples/HtmlToPdf.RenderingModes.cs) | work with the renderer process the application keeps between conversions: its global settings, an early start, its replacement and its status |
| [`HtmlToPdf.Parallel`](quickstarts/Samples/HtmlToPdf.Parallel.cs) | run several conversions at the same time and merge the results into one document |
| [`HtmlToPdf.Standards`](quickstarts/Samples/HtmlToPdf.Standards.cs) | produce PDF/UA and PDF/A documents |
| [`HtmlToPdf.Security`](quickstarts/Samples/HtmlToPdf.Security.cs) | set the passwords, the permissions and the document properties |
| [`HtmlToPdf.DigitalSignature`](quickstarts/Samples/HtmlToPdf.DigitalSignature.cs) | sign the PDF with a visible PAdES signature; a timestamp server URL as second argument raises the level from B-B to B-T |
| [`HtmlToPdf.ElectronicInvoice`](quickstarts/Samples/HtmlToPdf.ElectronicInvoice.cs) | build a Factur-X / ZUGFeRD invoice: the page from HTML, the invoice XML embedded, PDF/A-3 and PDF/UA-1 |
| [`HtmlToImage`](quickstarts/Samples/HtmlToImage.cs) | save a web page as a PNG image |
| [`HtmlToMarkdown`](quickstarts/Samples/HtmlToMarkdown.cs) | turn a web page or an HTML string into Markdown and select the main content with a CSS selector |
| [`WordToPdf`](quickstarts/Samples/WordToPdf.cs) | convert a Word DOCX document to PDF |
| [`ExcelToPdf`](quickstarts/Samples/ExcelToPdf.cs) | convert an Excel XLSX workbook to PDF |
| [`RtfToPdf`](quickstarts/Samples/RtfToPdf.cs) | convert an RTF document to PDF |
| [`MarkdownToPdf`](quickstarts/Samples/MarkdownToPdf.cs) | convert a Markdown file to PDF |
| [`WordToMarkdown`](quickstarts/Samples/WordToMarkdown.cs) | convert a Word DOCX document to Markdown and save its pictures as files |
| [`ExcelToMarkdown`](quickstarts/Samples/ExcelToMarkdown.cs) | convert an Excel XLSX workbook to Markdown tables, one heading per worksheet |
| [`RtfToMarkdown`](quickstarts/Samples/RtfToMarkdown.cs) | convert an RTF document to Markdown |
| [`PdfDocument.MultipleHtml`](quickstarts/Samples/PdfDocument.MultipleHtml.cs) | place several HTML documents one after another in the same PDF with `PdfDocument.AddHtml` |
| [`PdfEditor.EditPages`](quickstarts/Samples/PdfEditor.EditPages.cs) | change an existing PDF: a new cover page from HTML, a rotated page, a bookmark |
| [`PdfEditor.Stamp`](quickstarts/Samples/PdfEditor.Stamp.cs) | repeat an HTML stamp on the pages of an existing PDF |
| [`PdfEditor.FillForm`](quickstarts/Samples/PdfEditor.FillForm.cs) | create form fields from code and fill them in an existing PDF; the `flatten` argument makes the values part of the page |
| [`PdfEditor.SignatureFields`](quickstarts/Samples/PdfEditor.SignatureFields.cs) | create a signature field for each signer marked in the HTML page and sign the first one |
| [`PdfMerge.PageRanges`](quickstarts/Samples/PdfMerge.PageRanges.cs) | merge whole documents, selected pages and a blank page, with a bookmark for each part |
| [`PdfSplit`](quickstarts/Samples/PdfSplit.cs) | extract page ranges and split a document into one file per page |
| [`PdfRedactor.Redact`](quickstarts/Samples/PdfRedactor.Redact.cs) | remove a name, email addresses, phone numbers and IBANs from a PDF for good |
| [`PdfTagger.AutoTag`](quickstarts/Samples/PdfTagger.AutoTag.cs) | add accessibility tags to a PDF that has none, save it as PDF/UA-1 and print a report of what was tagged |
| [`PdfProcessor.PdfToText`](quickstarts/Samples/PdfProcessor.PdfToText.cs) | extract the text of a PDF in the page layout or in reading order |
| [`PdfProcessor.FindText`](quickstarts/Samples/PdfProcessor.FindText.cs) | search a PDF for a text and print where each match is on its page |
| [`PdfProcessor.PdfToImage`](quickstarts/Samples/PdfProcessor.PdfToImage.cs) | render the pages of a PDF as PNG images |
| [`PdfProcessor.ExtractImages`](quickstarts/Samples/PdfProcessor.ExtractImages.cs) | save the images stored inside a PDF |
| [`PdfProcessor.PdfToMarkdown`](quickstarts/Samples/PdfProcessor.PdfToMarkdown.cs) | convert a PDF to Markdown: headings, lists, tables and links detected in the page content, images saved as PNG files |
| [`TaggedPdfToMarkdown`](quickstarts/Samples/TaggedPdfToMarkdown.cs) | convert a tagged PDF to Markdown from its structure tree; the sample report is tagged first |
| [`PdfOptimizer`](quickstarts/Samples/PdfOptimizer.cs) | optimize the size of a PDF and show both sizes |
| [`PdfStandardConverter`](quickstarts/Samples/PdfStandardConverter.cs) | convert a PDF that already exists to PDF/A-2b and show the open issues |
| [`PdfEditor.ReadDetails`](quickstarts/Samples/PdfEditor.ReadDetails.cs) | show the signatures, attached files and annotations found in a PDF |
| [`PdfRedactor.TextLines`](quickstarts/Samples/PdfRedactor.TextLines.cs) | show the text lines of one page and where they are |
| [`PdfProcessor.Printers`](quickstarts/Samples/PdfProcessor.Printers.cs) | show the installed printers and what the default printer supports, with no print job |

The input files are in `quickstarts/Files`: a Word document, an Excel workbook, an RTF and a Markdown document, a PDF with text and images, a report without tags, an invoice as HTML and as EN 16931 XML, an HTML page with signature marks, and `hiqpdf.pfx`, a self-signed certificate for the signature samples (password `hiqpdf`). The certificate is for tests only.

## The documentation samples

Each folder under `docs-samples` is one topic of the [HiQPdf Next documentation](https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/). Inside it, `README.md` links to the topic and lists the samples in the order of the topic, and every sample is a file of its own: C#, shell, Dockerfile, HTML, XML, JSON or YAML. The `README.md` also has the code of each sample below the list, so a topic can be read in one page. The samples are the text of the documentation. Many are fragments of a controller or of a page, so read them next to the topic.

| Topic | Samples |
|---|---|
| [Add Attachments to Generated PDF](docs-samples/add-attachments-to-generated-pdf) | 3 |
| [Add Bookmarks and Open Action to Generated PDF](docs-samples/add-bookmarks-and-open-action) | 3 |
| [Add Excel Workbooks to PDF Documents](docs-samples/add-excel-workbooks-to-pdf-documents) | 2 |
| [Add File Attachments to Existing PDF](docs-samples/add-file-attachments-to-existing-pdf) | 3 |
| [Add Header and Footer to PDF from Multiple HTML](docs-samples/html-header-footer-merge-pdf) | 3 |
| [Add HTML as Image to Existing PDF](docs-samples/add-html-as-image-to-existing-pdf) | 2 |
| [Add HTML in Header and Footer Using Browser Mode](docs-samples/html-header-footer-browser-mode) | 3 |
| [Add HTML in Header and Footer with Page Numbers](docs-samples/html-header-footer) | 5 |
| [Add HTML Stamp with Page Numbering to Existing PDF](docs-samples/stamp-with-html-existing-pdf) | 3 |
| [Add HTML Stamp with Page Numbering to Generated PDF](docs-samples/stamp-with-html-generated-pdf) | 4 |
| [Add HTML to Existing PDF](docs-samples/add-html-to-existing-pdf) | 4 |
| [Add Images to Existing PDF](docs-samples/add-images-to-existing-pdf) | 1 |
| [Add Link Annotations to Existing PDF](docs-samples/add-link-annotations-to-existing-pdf) | 2 |
| [Add Markdown Content to PDF Documents](docs-samples/add-markdown-content-to-pdf-documents) | 3 |
| [Add Pages of Other PDF Documents to Existing PDF](docs-samples/add-pdf-pages-to-existing-pdf) | 2 |
| [Add Polylines, Polygons and Paths to Existing PDF](docs-samples/add-paths-and-polygons-to-existing-pdf) | 1 |
| [Add RTF Documents to PDF Documents](docs-samples/add-rtf-documents-to-pdf-documents) | 3 |
| [Add Shapes to Existing PDF](docs-samples/add-shapes-to-existing-pdf) | 1 |
| [Add Signature Fields from HTML Elements](docs-samples/add-signature-fields-from-html-elements) | 1 |
| [Add Text Annotations to Existing PDF](docs-samples/add-text-annotations-to-existing-pdf) | 2 |
| [Add Text to Existing PDF](docs-samples/add-text-to-existing-pdf) | 4 |
| [Add Word Documents to PDF Documents](docs-samples/add-word-documents-to-pdf-documents) | 3 |
| [Add, Insert, Move, Rotate and Remove PDF Pages](docs-samples/add-insert-move-rotate-and-remove-pdf-pages) | 5 |
| [Apply Redaction Annotations in PDF](docs-samples/apply-redaction-annotations-in-pdf) | 3 |
| [Authentication Handling](docs-samples/authentication-handling) | 2 |
| [Auto Create Table of Contents](docs-samples/auto-create-table-of-contents) | 10 |
| [Auto Tag PDF for Accessibility](docs-samples/auto-tag-pdf-for-accessibility) | 5 |
| [Build and Publish Demo Applications](docs-samples/build-and-publish-demo-applications) | 33 |
| [Change the Page Boxes of Existing PDF](docs-samples/change-page-boxes-of-existing-pdf) | 2 |
| [Control Page Breaks in PDF with CSS Attributes](docs-samples/page-breaks-control) | 2 |
| [Convert Excel XLSX to Markdown](docs-samples/convert-excel-xlsx-to-markdown) | 9 |
| [Convert Excel XLSX to PDF](docs-samples/convert-excel-xlsx-to-pdf) | 26 |
| [Convert Existing PDF to PDF/A](docs-samples/convert-pdf-documents-to-pdfa) | 4 |
| [Convert HTML Documents with Web Fonts](docs-samples/web-fonts) | 1 |
| [Convert HTML through a Proxy Server](docs-samples/convert-html-through-proxy) | 1 |
| [Convert HTML to Markdown](docs-samples/convert-html-to-markdown) | 8 |
| [Convert Markdown to PDF](docs-samples/convert-markdown-to-pdf) | 16 |
| [Convert Multiple HTML Pages to PDF in Parallel](docs-samples/convert-multiple-html-to-pdf-in-parallel) | 1 |
| [Convert Multiple HTML to a Single PDF](docs-samples/merge-multiple-html-to-pdf) | 1 |
| [Convert PDF Pages to Images](docs-samples/convert-pdf-pages-to-images) | 27 |
| [Convert PDF to Markdown](docs-samples/convert-pdf-to-markdown) | 10 |
| [Convert PDF to Text](docs-samples/convert-pdf-to-text) | 20 |
| [Convert RTF to Markdown](docs-samples/convert-rtf-to-markdown) | 7 |
| [Convert RTF to PDF](docs-samples/convert-rtf-to-pdf) | 26 |
| [Convert RTF to PDF with Document Headers and Footers](docs-samples/convert-rtf-to-pdf-with-document-headers-and-footers) | 3 |
| [Convert Tagged PDF to Markdown](docs-samples/convert-tagged-pdf-to-markdown) | 10 |
| [Convert URLs and HTML Strings to PDF](docs-samples/html-to-pdf-options) | 2 |
| [Convert Word DOCX to Markdown](docs-samples/convert-word-docx-to-markdown) | 7 |
| [Convert Word DOCX to PDF](docs-samples/convert-word-docx-to-pdf) | 19 |
| [Convert Word to PDF with Document Fonts](docs-samples/convert-word-to-pdf-with-document-fonts) | 4 |
| [Convert Word to PDF with Document Headers and Footers](docs-samples/convert-word-to-pdf-with-document-headers-and-footers) | 3 |
| [Convert Word to PDF with Outline, Open Action and Attachments](docs-samples/convert-word-to-pdf-with-outline-open-action-and-attachments) | 5 |
| [Create Electronic Invoices from Word](docs-samples/create-electronic-invoices-from-word) | 1 |
| [Create Factur-X, ZUGFeRD and XRechnung Electronic Invoices](docs-samples/create-electronic-invoice-pdf) | 1 |
| [Create Outlines, Internal Links and Table of Contents in PDF](docs-samples/auto-outlines-and-links) | 3 |
| [Create PDF Documents](docs-samples/create-pdf-documents) | 12 |
| [Create PDF Documents with File Attachments](docs-samples/create-pdf-documents-with-file-attachments) | 4 |
| [Create PDF Documents with Gradient Fills](docs-samples/create-pdf-documents-with-gradient-fills) | 3 |
| [Create PDF Documents with HTML as Image](docs-samples/create-pdf-documents-with-html-as-image) | 4 |
| [Create PDF Documents with HTML Content](docs-samples/create-pdf-documents-with-html-content) | 6 |
| [Create PDF Documents with Images](docs-samples/create-pdf-documents-with-images) | 5 |
| [Create PDF Documents with Link Annotations](docs-samples/create-pdf-documents-with-link-annotations) | 3 |
| [Create PDF Documents with Pages of Other PDF Documents](docs-samples/create-pdf-documents-with-pdf-pages) | 2 |
| [Create PDF Documents with Polylines, Polygons and Paths](docs-samples/create-pdf-documents-with-paths-and-polygons) | 2 |
| [Create PDF Documents with Shapes](docs-samples/create-pdf-documents-with-shapes) | 2 |
| [Create PDF Documents with Text](docs-samples/create-pdf-documents-with-text) | 12 |
| [Create PDF Documents with Text Annotations](docs-samples/create-pdf-documents-with-text-annotations) | 3 |
| [Create PDF Forms from Code](docs-samples/create-pdf-forms-from-code) | 3 |
| [Create PDF Forms from HTML Forms](docs-samples/create-pdf-forms-from-html-forms) | 2 |
| [Create PDF/UA and PDF/A Compliant Documents](docs-samples/create-pdfua-and-pdfa-documents) | 1 |
| [Create PDF/UA and PDF/A Documents](docs-samples/create-pdf-documents-with-standards) | 2 |
| [Digitally Sign Existing PDF](docs-samples/sign-existing-pdf) | 3 |
| [Extract Images from PDF](docs-samples/extract-images-from-pdf) | 24 |
| [Fill, Flatten and Edit PDF Forms](docs-samples/fill-flatten-and-edit-pdf-forms) | 4 |
| [Get the Text Lines and Words of PDF Pages with Their Positions](docs-samples/get-text-lines-and-words-with-positions) | 3 |
| [Getting Started with HiQPdf Next for .NET on Linux](docs-samples/getting-started-on-linux) | 9 |
| [Getting Started with HiQPdf Next for .NET on macOS](docs-samples/getting-started-on-macos) | 5 |
| [Getting Started with HiQPdf Next for .NET on Windows](docs-samples/getting-started-on-windows) | 5 |
| [HTML to Image Converter Overview](docs-samples/html-to-image-converter-overview) | 1 |
| [HTML to PDF Page Setup and Scaling](docs-samples/html-to-pdf-page-setup-and-scaling) | 15 |
| [HTML to PDF Rendering Modes and the Persistent Rendering Engine](docs-samples/html-to-pdf-rendering-modes) | 3 |
| [HTTP GET and POST Requests](docs-samples/http-get-and-post) | 1 |
| [License Installation](docs-samples/install-license) | 1 |
| [List, Extract and Remove Attached Files of Existing PDF](docs-samples/list-extract-and-remove-attached-files) | 4 |
| [Merge PDF Documents](docs-samples/merge-pdf-documents) | 5 |
| [Migrate HTML to PDF Page Setup and Headers from HiQPdf Classic](docs-samples/migrate-html-to-pdf-from-classic) | 6 |
| [Overview of HiQPdf Next for .NET](docs-samples/hiqpdf-next-overview) | 3 |
| [PDF Digital Signatures](docs-samples/pdf-digital-signatures) | 2 |
| [PDF Security Settings](docs-samples/pdf-security-settings) | 2 |
| [PDF Viewer Settings](docs-samples/pdf-viewer-settings) | 3 |
| [Preserve HTML Form Values in PDF](docs-samples/preserve-html-form-values) | 1 |
| [Print PDF Documents](docs-samples/print-pdf-files) | 9 |
| [Publish HiQPdf Next ASP.NET Demo to Docker on Linux](docs-samples/publish-to-docker-on-linux) | 14 |
| [Publish HiQPdf Next ASP.NET Demo to Docker on Windows](docs-samples/publish-to-docker-on-windows) | 9 |
| [Read the Digital Signatures of Existing PDF](docs-samples/read-digital-signatures-of-existing-pdf) | 3 |
| [Read, Change and Remove Annotations of Existing PDF](docs-samples/read-change-and-remove-pdf-annotations) | 4 |
| [Redact Areas and Pages of PDF](docs-samples/redact-areas-and-pages-in-pdf) | 3 |
| [Redact Text and Personal Data in PDF](docs-samples/redact-text-and-personal-data-in-pdf) | 5 |
| [Reduce the File Size of Existing PDF](docs-samples/optimize-pdf-file-size) | 4 |
| [Repeat HTML Tables Header and Footer in PDF Pages](docs-samples/repeat-html-table-header) | 2 |
| [Retrieve HTML Element Positions in PDF](docs-samples/retrieve-html-element-positions-in-pdf) | 2 |
| [Retrieve HTML to PDF Conversion Information](docs-samples/retrieve-html-to-pdf-conversion-information) | 2 |
| [Search for Text in PDF](docs-samples/search-for-text-in-pdf) | 19 |
| [Select HTML Elements to Convert to Image](docs-samples/select-html-elements-to-convert-to-image) | 1 |
| [Select HTML Elements to Convert to PDF](docs-samples/select-html-elements-to-convert-to-pdf) | 1 |
| [Select HTML Elements to Exclude from Image](docs-samples/select-html-elements-to-exclude-from-image) | 1 |
| [Select HTML Elements to Exclude from PDF](docs-samples/select-html-elements-to-exclude-from-pdf) | 1 |
| [Select Media Type to Render a Different Layout for Screen or for Print](docs-samples/media-type-selection) | 1 |
| [Set Conversion Triggering Mode](docs-samples/triggering-mode) | 3 |
| [Set HTTP Request Cookies](docs-samples/custom-http-cookies) | 1 |
| [Set HTTP Request Headers](docs-samples/custom-http-headers) | 1 |
| [Split PDF Documents](docs-samples/split-pdf-documents) | 4 |
| [Transfer HTML Form Values to Another Page](docs-samples/transfer-html-form-values) | 1 |
| [Using HiQPdf Next for .NET in Amazon ECS on AWS Fargate](docs-samples/publish-to-amazon-ecs) | 9 |
| [Using HiQPdf Next for .NET in AWS Elastic Beanstalk on Linux](docs-samples/publish-to-aws-elastic-beanstalk-linux) | 4 |
| [Using HiQPdf Next for .NET in AWS Elastic Beanstalk on Windows](docs-samples/publish-to-aws-elastic-beanstalk-windows) | 2 |
| [Using HiQPdf Next for .NET in AWS Lambda](docs-samples/publish-to-aws-lambda) | 7 |
| [Using HiQPdf Next for .NET in Azure Container Apps](docs-samples/publish-to-azure-container-apps) | 7 |
| [Using HiQPdf Next for .NET in Azure Functions on Linux](docs-samples/publish-to-azure-function-linux) | 14 |
| [Using HiQPdf Next for .NET in Google Cloud Run](docs-samples/publish-to-google-cloud-run) | 7 |
| [Using HiQPdf Next for .NET in Kubernetes](docs-samples/publish-to-kubernetes) | 7 |
| [Using HiQPdf Next for .NET on Azure App Service for Linux](docs-samples/publish-to-azure-app-service-linux) | 5 |

## The demo applications

The two folders below hold the source code of the archives from the [downloads page](https://www.hiqpdf.com/downloads), unchanged. Each application has one set of source files and a project file for every platform, for .NET 10 and for .NET 8.

| Folder | Application | Start it with |
|---|---|---|
| [`demo/AspNetDemo`](demo) | The ASP.NET Core demo: a page for every feature of HiQPdf Next, with its C# code in a controller | `dotnet run --project HiQPdf_Next_AspNetDemo_Windows_net10.0.csproj`, opens `http://localhost:28100` |
| [`demo/ConsoleDemo`](demo) | A command-line URL to PDF converter in one file | `dotnet run --project HiQPdf_Next_ConsoleDemo_Windows_net10.0.csproj -- "https://www.example.com"` |
| [`classic-demo/AspNetDemo`](classic-demo) | The HiQPdf Classic demo, written with the Classic API in the `HiQPdf` namespace and built on the `HiQPdf.Windows`, `HiQPdf.Linux` and `HiQPdf.MacOS` packages, which render with the engine of HiQPdf Next | `dotnet run --project HiQPdf_Classic_AspNetDemo_Windows_net10.0.csproj`, opens `http://localhost:28150` |

Replace `Windows` in the project name with your platform. The ASP.NET demos are started with `dotnet run`, from Visual Studio or from a publish folder, because a build does not copy their `wwwroot` folder to `bin`. [`demo/README.md`](demo/README.md) and [`classic-demo/README.md`](classic-demo/README.md) have the details.

## DinkToPdf projects

A project that uses DinkToPdf or Haukcode.WkHtmlToPdfDotNet can run on HiQPdf Next with its code unchanged: [`migration/dinktopdf`](migration/dinktopdf) contains `DinkToPdfAdapter.cs`, a source file that declares the same classes and converts with HiQPdf Next, a console sample, and the settings it applies.

## Where to go next

- [Quick start](https://www.hiqpdf.com/hiqpdf-next-quick-start) and [HTML to PDF in C#](https://www.hiqpdf.com/html-to-pdf-csharp-guide), two guides on the website
- [Online demo](https://www.hiqpdf.com/hiqpdf-next-aspnet-demo): the application from [`demo/`](demo), running. The [downloads page](https://www.hiqpdf.com/downloads) has the demos as Zip archives
- [From HiQPdf Classic to HiQPdf Next](https://www.hiqpdf.com/hiqpdf-classic-to-next-migration) and [from wkhtmltopdf to HiQPdf Next](https://www.hiqpdf.com/wkhtmltopdf-to-hiqpdf-next)
- [Agent skills for HiQPdf Next](https://github.com/hiqpdf/hiqpdf-agent-skills): the API rules in a form that AI coding assistants load
- [All the HiQPdf packages on NuGet](https://www.nuget.org/profiles/HiQPdf), [release notes](https://www.hiqpdf.com/release-notes)
- [Licenses](https://www.hiqpdf.com/purchase) and [support](https://www.hiqpdf.com/support)

## License

The samples are published under the MIT license; see [LICENSE](LICENSE). HiQPdf Next itself is commercial software. Without a serial number it runs in demo mode, which is enough to evaluate it.
