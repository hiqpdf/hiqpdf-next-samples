# Convert Tagged PDF to Markdown

The Tagged PDF to Markdown Converter writes the content of tagged PDF documents as Markdown text. A tagged PDF document, like a PDF/UA document, marks its headings, paragraphs, lists, tables and links, and the converter uses these marks to write the Markdown structure exactly as the author of the document defined it.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/convert-tagged-pdf-to-markdown.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Convert a Tagged PDF to Markdown | 5 |
| `Sample2.cs` | Convert a Tagged PDF to Markdown | 6 |
| `Sample3.cs` | Pages to Convert | 5 |
| `Sample4.cs` | Pages to Convert | 1 |
| `Sample5.cs` | Open Password Protected PDFs | 2 |
| `Sample6.cs` | Images of the Figures | 1 |
| `Sample7.cs` | Images of the Figures | 8 |
| `Sample8.cs` | Check if the Tags Were Used | 3 |
| `Sample9.cs` | Asynchronous Methods | 1 |
| `Sample10.cs` | Code Sample - Convert Tagged PDF to Markdown | 143 |

## Sample1.cs - Convert a Tagged PDF to Markdown

```csharp
// Create a tagged PDF to Markdown converter instance
TaggedPdfToMarkdownConverter taggedPdfToMarkdownConverter = new TaggedPdfToMarkdownConverter();

// Convert the PDF file to a Markdown string
string markdown = taggedPdfToMarkdownConverter.ConvertToMarkdown("document.pdf");
```

## Sample2.cs - Convert a Tagged PDF to Markdown

```csharp
TaggedPdfToMarkdownConverter taggedPdfToMarkdownConverter = new TaggedPdfToMarkdownConverter();

string markdown = taggedPdfToMarkdownConverter.ConvertToMarkdown(pdfBytes);

// Write the Markdown text to a file encoded as UTF-8
File.WriteAllText("document.md", markdown);
```

## Sample3.cs - Pages to Convert

```csharp
// Convert the pages from 2 to 5
string markdown = taggedPdfToMarkdownConverter.ConvertToMarkdown("document.pdf", 2, 5);

// Convert from the page 3 to the end of the document
string markdownFromPage = taggedPdfToMarkdownConverter.ConvertToMarkdown("document.pdf", 3);
```

## Sample4.cs - Pages to Convert

```csharp
taggedPdfToMarkdownConverter.MaxPageCount = 10;
```

## Sample5.cs - Open Password Protected PDFs

```csharp
taggedPdfToMarkdownConverter.UserPassword = "user-password";
taggedPdfToMarkdownConverter.OwnerPassword = "owner-password";
```

## Sample6.cs - Images of the Figures

```csharp
taggedPdfToMarkdownConverter.ImageMode = TaggedPdfToMarkdownImageMode.Embed;
```

## Sample7.cs - Images of the Figures

```csharp
taggedPdfToMarkdownConverter.ImageMode = TaggedPdfToMarkdownImageMode.File;

// The folder where the image files are saved
taggedPdfToMarkdownConverter.ImagesFolder = "output/document_images";

// Optionally set the path used by the links of the Markdown text and the name of the files
taggedPdfToMarkdownConverter.ImagesLinkPath = "document_images";
taggedPdfToMarkdownConverter.ImageFileName = "figure";
```

## Sample8.cs - Check if the Tags Were Used

```csharp
string markdown = taggedPdfToMarkdownConverter.ConvertToMarkdown(pdfBytes);

bool documentWasTagged = taggedPdfToMarkdownConverter.DocumentStructureUsed;
```

## Sample9.cs - Asynchronous Methods

```csharp
string markdown = await taggedPdfToMarkdownConverter.ConvertToMarkdownAsync(pdfBytes, cancellationToken);
```

## Sample10.cs - Code Sample - Convert Tagged PDF to Markdown

```csharp
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class TaggedPdfToMarkdownController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public TaggedPdfToMarkdownController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ConvertTaggedPdfToMarkdown(TaggedPdfToMarkdownViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            // Create the tagged PDF to Markdown converter instance with default options
            TaggedPdfToMarkdownConverter taggedPdfToMarkdownConverter = new TaggedPdfToMarkdownConverter();

            // Optionally set the user password to open a password-protected PDF
            if (!string.IsNullOrEmpty(model.UserPassword))
                taggedPdfToMarkdownConverter.UserPassword = model.UserPassword;

            // Optionally set the owner password to open a password-protected PDF
            if (!string.IsNullOrEmpty(model.OwnerPassword))
                taggedPdfToMarkdownConverter.OwnerPassword = model.OwnerPassword;

            // Leave the images of the figures out or embed them in the Markdown text
            taggedPdfToMarkdownConverter.ImageMode = model.ImageMode == "Embed" ? TaggedPdfToMarkdownImageMode.Embed : TaggedPdfToMarkdownImageMode.None;

            // PDF page number to start the conversion from
            int startPageNumber = model.StartPageNumber;

            // PDF page number to end the conversion at
            // If 0, the conversion continues to the end of the document
            int endPageNumber = 0;
            if (model.EndPageNumber.HasValue)
                endPageNumber = model.EndPageNumber.Value;

            byte[] inputPdfBytes = null;
            string outputFileName = null;

            // If an uploaded file exists, use it with priority
            if (model.PdfFile != null && model.PdfFile.Length > 0)
            {
                try
                {
                    using var ms = new MemoryStream();
                    await model.PdfFile.CopyToAsync(ms);
                    inputPdfBytes = ms.ToArray();
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to read the uploaded PDF file", ex);
                }

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFile.FileName) + ".md";
            }
            else
            {
                // Otherwise, fall back to the URL
                string pdfUrl = model.PdfFileUrl?.Trim();
                if (string.IsNullOrWhiteSpace(pdfUrl))
                    throw new Exception("No PDF file provided: upload a file or specify a URL");

                try
                {
                    if (pdfUrl.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
                    {
                        string localPath = new Uri(pdfUrl).LocalPath;
                        inputPdfBytes = await System.IO.File.ReadAllBytesAsync(localPath);
                    }
                    else
                    {
                        using var httpClient = new System.Net.Http.HttpClient();
                        inputPdfBytes = await httpClient.GetByteArrayAsync(pdfUrl);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Could not download the PDF file from URL", ex);
                }

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFileUrl) + ".md";
            }

            // Convert the PDF document to Markdown using the tags of the document
            string markdown = taggedPdfToMarkdownConverter.ConvertToMarkdown(inputPdfBytes, startPageNumber, endPageNumber);

            // Encode the Markdown text as UTF-8 bytes
            byte[] outputMarkdownBytes = Encoding.UTF8.GetBytes(markdown);

            // Return the Markdown text as a downloadable file
            return File(outputMarkdownBytes, "text/markdown; charset=utf-8", outputFileName);
        }

        private TaggedPdfToMarkdownViewModel SetViewModel()
        {
            var model = new TaggedPdfToMarkdownViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "TaggedPdfToMarkdown".Length);

            model.PdfFileUrl = rootUrl + "/DemoFiles/Pdf/Personal_Data_Document.pdf";

            return model;
        }
    }
}
```
