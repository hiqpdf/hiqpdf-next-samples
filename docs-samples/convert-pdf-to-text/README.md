# Convert PDF to Text

The PDF to Text Converter component allows you to extract the text from PDF documents. This component is distributed as part of the HiQPdf.Next.PdfProcessor.Windows NuGet package when targeting Windows x64 and as part of the HiQPdf.Next.PdfProcessor.Linux package when targeting Linux x64. The Windows x64 package is referenced by the HiQPdf.Next.Windows metapackage and the Linux x64 package is referenced by the HiQPdf.Next.Linux metapackage.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/convert-pdf-to-text.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Create the PDF to Text Converter | 2 |
| `Sample2.cs` | Extracted Text Layout | 1 |
| `Sample3.cs` | Mark Page Breaks | 1 |
| `Sample4.cs` | Open Password Protected PDFs | 2 |
| `Sample5.cs` | Extracted Page Range Limit | 1 |
| `Sample6.cs` | Extracted Page Range Limit | 1 |
| `Sample7.cs` | Convert PDF to Text | 1 |
| `Sample8.cs` | Convert PDF to Text | 1 |
| `Sample9.cs` | Convert PDF to Text | 1 |
| `Sample10.cs` | Convert PDF to Text | 2 |
| `Sample11.cs` | Convert PDF to Text | 2 |
| `Sample12.cs` | Convert PDF to Text | 2 |
| `Sample13.cs` | Asynchronous PDF to Text Methods | 1 |
| `Sample14.cs` | Asynchronous PDF to Text Methods | 1 |
| `Sample15.cs` | Asynchronous PDF to Text Methods | 1 |
| `Sample16.cs` | Asynchronous PDF to Text Methods | 2 |
| `Sample17.cs` | Asynchronous PDF to Text Methods | 2 |
| `Sample18.cs` | Asynchronous PDF to Text Methods | 2 |
| `Sample19.cs` | Conversion Info | 1 |
| `Sample20.cs` | Code Sample - Convert PDF to Text | 146 |

## Sample1.cs - Create the PDF to Text Converter

```csharp
// Create a new PDF to Text converter instance
PdfToTextConverter pdfToTextConverter = new PdfToTextConverter();
```

## Sample2.cs - Extracted Text Layout

```csharp
pdfToTextConverter.TextLayout = PdfToTextLayout.Original;
```

## Sample3.cs - Mark Page Breaks

```csharp
pdfToTextConverter.MarkPageBreaks = true;
```

## Sample4.cs - Open Password Protected PDFs

```csharp
pdfToTextConverter.UserPassword = userPasswordString;
pdfToTextConverter.OwnerPassword = ownerPasswordString;
```

## Sample5.cs - Extracted Page Range Limit

```csharp
pdfToTextConverter.MaxPageCount = 0;
```

## Sample6.cs - Extracted Page Range Limit

```csharp
pdfToTextConverter.MaxPageCount = 10;
```

## Sample7.cs - Convert PDF to Text

```csharp
string extractedText = pdfToTextConverter.ConvertToText(inputPdfBytes);
```

## Sample8.cs - Convert PDF to Text

```csharp
string extractedText = pdfToTextConverter.ConvertToText(inputPdfBytes, startPageNumber);
```

## Sample9.cs - Convert PDF to Text

```csharp
string extractedText = pdfToTextConverter.ConvertToText(inputPdfBytes, startPageNumber, endPageNumber);
```

## Sample10.cs - Convert PDF to Text

```csharp
string extractedText = pdfToTextConverter.ConvertToText(inputPdfStream);
string extractedText = pdfToTextConverter.ConvertToText(inputPdfFile);
```

## Sample11.cs - Convert PDF to Text

```csharp
string extractedText = pdfToTextConverter.ConvertToText(inputPdfStream, startPageNumber);
string extractedText = pdfToTextConverter.ConvertToText(inputPdfFile, startPageNumber);
```

## Sample12.cs - Convert PDF to Text

```csharp
string extractedText = pdfToTextConverter.ConvertToText(inputPdfStream, startPageNumber, endPageNumber);
string extractedText = pdfToTextConverter.ConvertToText(inputPdfFile, startPageNumber, endPageNumber);
```

## Sample13.cs - Asynchronous PDF to Text Methods

```csharp
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfBytes);
```

## Sample14.cs - Asynchronous PDF to Text Methods

```csharp
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfBytes, startPageNumber);
```

## Sample15.cs - Asynchronous PDF to Text Methods

```csharp
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfBytes, startPageNumber, endPageNumber);
```

## Sample16.cs - Asynchronous PDF to Text Methods

```csharp
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfStream);
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfFile);
```

## Sample17.cs - Asynchronous PDF to Text Methods

```csharp
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfStream, startPageNumber);
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfFile, startPageNumber);
```

## Sample18.cs - Asynchronous PDF to Text Methods

```csharp
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfStream, startPageNumber, endPageNumber);
string extractedText = await pdfToTextConverter.ConvertToTextAsync(inputPdfFile, startPageNumber, endPageNumber);
```

## Sample19.cs - Conversion Info

```csharp
int numberOfPagesConverted = pdfToTextConverter.ConversionInfo.PageCount;
```

## Sample20.cs - Code Sample - Convert PDF to Text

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
    public class PdfToTextController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public PdfToTextController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ConvertPdfToText(PdfToTextViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            // Create the PDF to Text converter instance with default options
            PdfToTextConverter pdfToTextConverter = new PdfToTextConverter();

            // Optionally set the user password to open a password-protected PDF
            if (!string.IsNullOrEmpty(model.UserPassword))
                pdfToTextConverter.UserPassword = model.UserPassword;

            // Optionally set the owner password to open a password-protected PDF
            if (!string.IsNullOrEmpty(model.OwnerPassword))
                pdfToTextConverter.OwnerPassword = model.OwnerPassword;

            // Configure the output text layout
            pdfToTextConverter.TextLayout = model.TextLayout == "Original" ? PdfToTextLayout.Original : PdfToTextLayout.Reading;

            // Mark PDF page breaks with the PdfToTextConverter.PAGE_BREAK_MARK special character
            pdfToTextConverter.MarkPageBreaks = model.MarkPageBreaks;

            // PDF page number to start text extraction from
            int startPageNumber = model.StartPageNumber;

            // PDF page number to end text extraction at
            // If 0, extraction continues to the end of the document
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

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFile.FileName) + ".txt";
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

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFileUrl) + ".txt";
            }

            // Extract text from the specified PDF page range
            string extractedText = pdfToTextConverter.ConvertToText(inputPdfBytes, startPageNumber, endPageNumber);

            // Encode the extracted text as UTF-8 bytes
            byte[] outputTextBytes = Encoding.UTF8.GetBytes(extractedText);

            // Return the text as a downloadable file
            return File(outputTextBytes, "text/plain; charset=utf-8", outputFileName);
        }

        private PdfToTextViewModel SetViewModel()
        {
            var model = new PdfToTextViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "PdfToText".Length);

            model.PdfFileUrl = rootUrl + "/DemoFiles/PdfProcessor/PDF_Document.pdf";

            return model;
        }
    }
}
```
