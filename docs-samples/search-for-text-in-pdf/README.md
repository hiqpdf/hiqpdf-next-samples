# Search for Text in PDF

The PDF to Text Converter component allows you to search for text in PDF documents and retrieve the text location and bounding rectangle information in PDF documents. This component is distributed as part of the HiQPdf.Next.PdfProcessor.Windows NuGet package when targeting Windows x64 and as part of the HiQPdf.Next.PdfProcessor.Linux package when targeting Linux x64. The Windows x64 package is referenced by the HiQPdf.Next.Windows metapackage and the Linux x64 package is referenced by the HiQPdf.Next.Linux metapackage.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/search-for-text-in-pdf.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Create the PDF to Text Converter | 2 |
| `Sample2.cs` | Open Password Protected PDFs | 2 |
| `Sample3.cs` | Searched Page Range Limit | 1 |
| `Sample4.cs` | Searched Page Range Limit | 1 |
| `Sample5.cs` | Find Text in PDF | 1 |
| `Sample6.cs` | Find Text in PDF | 1 |
| `Sample7.cs` | Find Text in PDF | 1 |
| `Sample8.cs` | Find Text in PDF | 2 |
| `Sample9.cs` | Find Text in PDF | 2 |
| `Sample10.cs` | Find Text in PDF | 2 |
| `Sample11.cs` | Asynchronous Methods to Find Text in PDF | 1 |
| `Sample12.cs` | Asynchronous Methods to Find Text in PDF | 1 |
| `Sample13.cs` | Asynchronous Methods to Find Text in PDF | 1 |
| `Sample14.cs` | Asynchronous Methods to Find Text in PDF | 2 |
| `Sample15.cs` | Asynchronous Methods to Find Text in PDF | 2 |
| `Sample16.cs` | Asynchronous Methods to Find Text in PDF | 2 |
| `Sample17.cs` | Conversion Info | 1 |
| `Sample18.cs` | Search with the PDF Redactor | 5 |
| `Sample19.cs` | Code Sample - Find Text in PDF | 154 |

## Sample1.cs - Create the PDF to Text Converter

```csharp
// Create a new PDF to Text converter instance
PdfToTextConverter pdfToTextConverter = new PdfToTextConverter();
```

## Sample2.cs - Open Password Protected PDFs

```csharp
pdfToTextConverter.UserPassword = userPasswordString;
pdfToTextConverter.OwnerPassword = ownerPasswordString;
```

## Sample3.cs - Searched Page Range Limit

```csharp
pdfToTextConverter.MaxPageCount = 0;
```

## Sample4.cs - Searched Page Range Limit

```csharp
pdfToTextConverter.MaxPageCount = 10;
```

## Sample5.cs - Find Text in PDF

```csharp
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfBytes, textToFindString, caseSensitive, wholeWord);
```

## Sample6.cs - Find Text in PDF

```csharp
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfBytes, textToFindString, startPageNumber, caseSensitive, wholeWord);
```

## Sample7.cs - Find Text in PDF

```csharp
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfBytes, textToFindString, startPageNumber, endPageNumber, caseSensitive, wholeWord);
```

## Sample8.cs - Find Text in PDF

```csharp
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfStream, textToFindString, caseSensitive, wholeWord);
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfFile, textToFindString, caseSensitive, wholeWord);
```

## Sample9.cs - Find Text in PDF

```csharp
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfStream, textToFindString, startPageNumber, caseSensitive, wholeWord);
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfFile, textToFindString, startPageNumber, caseSensitive, wholeWord);
```

## Sample10.cs - Find Text in PDF

```csharp
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfStream, textToFindString, startPageNumber, endPageNumber, caseSensitive, wholeWord);
FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfFile, textToFindString, startPageNumber, endPageNumber, caseSensitive, wholeWord);
```

## Sample11.cs - Asynchronous Methods to Find Text in PDF

```csharp
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfBytes, textToFindString, caseSensitive, wholeWord);
```

## Sample12.cs - Asynchronous Methods to Find Text in PDF

```csharp
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfBytes, textToFindString, startPageNumber, caseSensitive, wholeWord);
```

## Sample13.cs - Asynchronous Methods to Find Text in PDF

```csharp
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfBytes, textToFindString, startPageNumber, endPageNumber, caseSensitive, wholeWord);
```

## Sample14.cs - Asynchronous Methods to Find Text in PDF

```csharp
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfStream, textToFindString, caseSensitive, wholeWord);
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfFile, textToFindString, caseSensitive, wholeWord);
```

## Sample15.cs - Asynchronous Methods to Find Text in PDF

```csharp
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfStream, textToFindString, startPageNumber, caseSensitive, wholeWord);
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfFile, textToFindString, startPageNumber, caseSensitive, wholeWord);
```

## Sample16.cs - Asynchronous Methods to Find Text in PDF

```csharp
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfStream, textToFindString, startPageNumber, endPageNumber, caseSensitive, wholeWord);
FindTextLocation[] findTextLocations = await pdfToTextConverter.FindTextAsync(inputPdfFile, textToFindString, startPageNumber, endPageNumber, caseSensitive, wholeWord);
```

## Sample17.cs - Conversion Info

```csharp
int numberOfPagesSearched = pdfToTextConverter.ConversionInfo.PageCount;
```

## Sample18.cs - Search with the PDF Redactor

```csharp
using PdfRedactor pdfRedactor = new PdfRedactor(inputPdfBytes, null);

List<PdfTextMatch> matches = await pdfRedactor.FindTextAsync("total amount", false, true, cancellationToken);
foreach (PdfTextMatch match in matches)
    Console.WriteLine("Page {0}: {1}", match.PageNumber, match.Text);
```

## Sample19.cs - Code Sample - Find Text in PDF

```csharp
using System;
using System.IO;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class FindPdfTextController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public FindPdfTextController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> FindPdfText(FindPdfTextViewModel model)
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

            // PDF page number to start text search from
            int startPageNumber = model.StartPageNumber;

            // PDF page number to end text search at
            // If 0, search continues to the end of the document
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

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFile.FileName) + "_Highlighted.pdf";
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

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFileUrl) + "_Highlighted.pdf";
            }

            // Search text in PDF
            FindTextLocation[] findTextLocations = pdfToTextConverter.FindText(inputPdfBytes, model.TextToFind,
                        startPageNumber, endPageNumber, model.CaseSensitive, model.WholeWord);

            // Open the PDF in editor
            string password = string.IsNullOrEmpty(model.OwnerPassword) ? model.UserPassword : model.OwnerPassword;
            using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, password);

            // Highlight the found text in PDF
            foreach (FindTextLocation findTextLocation in findTextLocations)
            {
                PdfRectangleElement highlightRectangle = new PdfRectangleElement(findTextLocation.X, findTextLocation.Y,
                    findTextLocation.Width, findTextLocation.Height);
                highlightRectangle.BorderColor = PdfColor.Yellow;

                pdfEditor.AddRectangle(findTextLocation.PageNumber, highlightRectangle);
            }

            // Save the highlighted PDF in a memory buffer
            byte[] outPdfBuffer = pdfEditor.Save();

            // Return the highlighted PDF as a downloadable file
            return File(outPdfBuffer, "application/pdf", outputFileName);
        }

        private FindPdfTextViewModel SetViewModel()
        {
            var model = new FindPdfTextViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "FindPdfText".Length);

            model.PdfFileUrl = rootUrl + "/DemoFiles/PdfProcessor/PDF_Document.pdf";

            return model;
        }
    }
}
```
