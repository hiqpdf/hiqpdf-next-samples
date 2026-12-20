# Convert PDF Pages to Images

The PDF to Image Converter component allows you to convert PDF pages into PNG images. This component is distributed as part of the HiQPdf.Next.PdfProcessor.Windows NuGet package when targeting Windows x64 and as part of the HiQPdf.Next.PdfProcessor.Linux package when targeting Linux x64. The Windows x64 package is referenced by the HiQPdf.Next.Windows metapackage and the Linux x64 package is referenced by the HiQPdf.Next.Linux metapackage.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/convert-pdf-pages-to-images.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Create the PDF to Image Converter | 2 |
| `Sample2.cs` | Color Space of Resulting Images | 1 |
| `Sample3.cs` | Resolution of Resulting Images | 1 |
| `Sample4.cs` | Background Transparency of the Resulting Images | 1 |
| `Sample5.cs` | Open Password Protected PDFs | 2 |
| `Sample6.cs` | Converted Page Range Limit | 1 |
| `Sample7.cs` | Converted Page Range Limit | 1 |
| `Sample8.cs` | Convert PDF Pages to Images | 1 |
| `Sample9.cs` | Convert PDF Pages to Images | 1 |
| `Sample10.cs` | Convert PDF Pages to Images | 1 |
| `Sample11.cs` | Convert PDF Pages to Images | 2 |
| `Sample12.cs` | Convert PDF Pages to Images | 2 |
| `Sample13.cs` | Convert PDF Pages to Images | 2 |
| `Sample14.cs` | Convert PDF Pages to Images | 3 |
| `Sample15.cs` | Convert PDF Pages to Images | 3 |
| `Sample16.cs` | Convert PDF Pages to Images | 3 |
| `Sample17.cs` | Asynchronous PDF to Image Methods | 1 |
| `Sample18.cs` | Asynchronous PDF to Image Methods | 1 |
| `Sample19.cs` | Asynchronous PDF to Image Methods | 1 |
| `Sample20.cs` | Asynchronous PDF to Image Methods | 2 |
| `Sample21.cs` | Asynchronous PDF to Image Methods | 2 |
| `Sample22.cs` | Asynchronous PDF to Image Methods | 2 |
| `Sample23.cs` | Asynchronous PDF to Image Methods | 3 |
| `Sample24.cs` | Asynchronous PDF to Image Methods | 3 |
| `Sample25.cs` | Asynchronous PDF to Image Methods | 3 |
| `Sample26.cs` | Conversion Info | 1 |
| `Sample27.cs` | Code Sample - Convert PDF Pages to Images | 188 |

## Sample1.cs - Create the PDF to Image Converter

```csharp
// Create a new PDF to Image converter instance
PdfToImageConverter pdfToImageConverter = new PdfToImageConverter();
```

## Sample2.cs - Color Space of Resulting Images

```csharp
pdfToImageConverter.ColorSpace = PdfPageImageColorSpace.RGB;
```

## Sample3.cs - Resolution of Resulting Images

```csharp
pdfToImageConverter.Resolution = 150;
```

## Sample4.cs - Background Transparency of the Resulting Images

```csharp
pdfToImageConverter.TransparencyEnabled = true;
```

## Sample5.cs - Open Password Protected PDFs

```csharp
pdfToImageConverter.UserPassword = userPasswordString;
pdfToImageConverter.OwnerPassword = ownerPasswordString;
```

## Sample6.cs - Converted Page Range Limit

```csharp
pdfToImageConverter.MaxPageCount = 0;
```

## Sample7.cs - Converted Page Range Limit

```csharp
pdfToImageConverter.MaxPageCount = 10;
```

## Sample8.cs - Convert PDF Pages to Images

```csharp
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfBytes);
```

## Sample9.cs - Convert PDF Pages to Images

```csharp
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfBytes, startPageNumber);
```

## Sample10.cs - Convert PDF Pages to Images

```csharp
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfBytes, startPageNumber, endPageNumber);
```

## Sample11.cs - Convert PDF Pages to Images

```csharp
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfStream);
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfFile);
```

## Sample12.cs - Convert PDF Pages to Images

```csharp
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfStream, startPageNumber);
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfFile, startPageNumber);
```

## Sample13.cs - Convert PDF Pages to Images

```csharp
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfStream, startPageNumber, endPageNumber);
PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfFile, startPageNumber, endPageNumber);
```

## Sample14.cs - Convert PDF Pages to Images

```csharp
pdfToImageConverter.ConvertToImageFiles(inputPdfBytes, outputDirectory, imageFileName);
pdfToImageConverter.ConvertToImageFiles(inputPdfStream, outputDirectory, imageFileName);
pdfToImageConverter.ConvertToImageFiles(inputPdfFile, outputDirectory, imageFileName);
```

## Sample15.cs - Convert PDF Pages to Images

```csharp
pdfToImageConverter.ConvertToImageFiles(inputPdfBytes, startPageNumber, outputDirectory, imageFileName);
pdfToImageConverter.ConvertToImageFiles(inputPdfStream, startPageNumber, outputDirectory, imageFileName);
pdfToImageConverter.ConvertToImageFiles(inputPdfFile, startPageNumber, outputDirectory, imageFileName);
```

## Sample16.cs - Convert PDF Pages to Images

```csharp
pdfToImageConverter.ConvertToImageFiles(inputPdfBytes, startPageNumber, endPageNumber, outputDirectory, imageFileName);
pdfToImageConverter.ConvertToImageFiles(inputPdfStream, startPageNumber, endPageNumber, outputDirectory, imageFileName);
pdfToImageConverter.ConvertToImageFiles(inputPdfFile, startPageNumber, endPageNumber, outputDirectory, imageFileName);
```

## Sample17.cs - Asynchronous PDF to Image Methods

```csharp
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfBytes);
```

## Sample18.cs - Asynchronous PDF to Image Methods

```csharp
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfBytes, startPageNumber);
```

## Sample19.cs - Asynchronous PDF to Image Methods

```csharp
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfBytes, startPageNumber, endPageNumber);
```

## Sample20.cs - Asynchronous PDF to Image Methods

```csharp
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfStream);
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfFile);
```

## Sample21.cs - Asynchronous PDF to Image Methods

```csharp
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfStream, startPageNumber);
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfFile, startPageNumber);
```

## Sample22.cs - Asynchronous PDF to Image Methods

```csharp
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfStream, startPageNumber, endPageNumber);
PdfPageImage[] pdfPageImages = await pdfToImageConverter.ConvertToImagesAsync(inputPdfFile, startPageNumber, endPageNumber);
```

## Sample23.cs - Asynchronous PDF to Image Methods

```csharp
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfBytes, outputDirectory, imageFileName);
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfStream, outputDirectory, imageFileName);
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfFile, outputDirectory, imageFileName);
```

## Sample24.cs - Asynchronous PDF to Image Methods

```csharp
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfBytes, startPageNumber, outputDirectory, imageFileName);
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfStream, startPageNumber, outputDirectory, imageFileName);
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfFile, startPageNumber, outputDirectory, imageFileName);
```

## Sample25.cs - Asynchronous PDF to Image Methods

```csharp
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfBytes, startPageNumber, endPageNumber, outputDirectory, imageFileName);
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfStream, startPageNumber, endPageNumber, outputDirectory, imageFileName);
await pdfToImageConverter.ConvertToImageFilesAsync(inputPdfFile, startPageNumber, endPageNumber, outputDirectory, imageFileName);
```

## Sample26.cs - Conversion Info

```csharp
int numberOfPagesConverted = pdfToImageConverter.ConversionInfo.PageCount;
```

## Sample27.cs - Code Sample - Convert PDF Pages to Images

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
    public class PdfToImageController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public PdfToImageController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ConvertPdfToImage(PdfToImageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            // Create the PDF to Image converter instance with default options
            PdfToImageConverter pdfToImageConverter = new PdfToImageConverter();

            // Optionally set the user password to open a password-protected PDF
            if (!string.IsNullOrEmpty(model.UserPassword))
                pdfToImageConverter.UserPassword = model.UserPassword;

            // Optionally set the owner password to open a password-protected PDF
            if (!string.IsNullOrEmpty(model.OwnerPassword))
                pdfToImageConverter.OwnerPassword = model.OwnerPassword;

            // Set the color space of the resulting images
            pdfToImageConverter.ColorSpace = SelectedColorSpace(model.ColorSpace);

            // Set the resolution of the resulting images
            pdfToImageConverter.Resolution = model.Resolution;

            // Set whether image background transparency is enabled
            pdfToImageConverter.TransparencyEnabled = model.TransparencyEnabled;

            // PDF page number to start conversion from
            int startPageNumber = model.StartPageNumber;

            // PDF page number to end conversion at
            // If 0, conversion continues to the end of the document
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

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFile.FileName);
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

                outputFileName = Path.GetFileNameWithoutExtension(model.PdfFileUrl);
            }

            // Convert to images the specified PDF page range
            PdfPageImage[] pdfPageImages = pdfToImageConverter.ConvertToImages(inputPdfBytes, startPageNumber, endPageNumber);

            if (pdfPageImages.Length == 1)
            {
                // Return the single image as a downloadable file
                outputFileName += ".png";
                return File(pdfPageImages[0].ImageData, "image/png", outputFileName);
            }
            else
            {
                // Build an in-memory ZIP with all page images
                using var zipMs = new MemoryStream();
                using (var zip = new System.IO.Compression.ZipArchive(zipMs, System.IO.Compression.ZipArchiveMode.Create, leaveOpen: true))
                {
                    foreach (var pdfPageImage in pdfPageImages)
                    {
                        var entry = zip.CreateEntry($"page-{pdfPageImage.PageNumber:000000}.png", System.IO.Compression.CompressionLevel.Fastest);

                        // Write the image bytes into the ZIP entry
                        using var entryStream = entry.Open();
                        entryStream.Write(pdfPageImage.ImageData, 0, pdfPageImage.ImageData.Length);
                    }
                }

                outputFileName += ".zip";

                // Copy ZIP memory stream to a byte array
                byte[] outputZipBytes = zipMs.ToArray();

                // Return the ZIP as a downloadable file
                return File(outputZipBytes, "application/zip", outputFileName);
            }
        }

        private PdfPageImageColorSpace SelectedColorSpace(string colorSpace)
        {
            switch (colorSpace)
            {
                case "RGB":
                    return PdfPageImageColorSpace.RGB;
                case "Mono":
                    return PdfPageImageColorSpace.Mono;
                case "Gray":
                    return PdfPageImageColorSpace.Gray;
                default:
                    return PdfPageImageColorSpace.RGB;
            }
        }

        private PdfToImageViewModel SetViewModel()
        {
            var model = new PdfToImageViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "PdfToImage".Length);

            model.PdfFileUrl = rootUrl + "/DemoFiles/PdfProcessor/PDF_Document.pdf";

            return model;
        }
    }
}
```
