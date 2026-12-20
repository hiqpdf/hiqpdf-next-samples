# Reduce the File Size of Existing PDF

The PdfOptimizer class makes an existing PDF file smaller while its pages keep their appearance. It saves the document in a more compact structure, keeps only one copy of the data that the file repeats, such as fonts and images copied into a document by merging, and compresses the data that was stored uncompressed. Images keep their resolution and nothing is taken out of the content of the pages.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/optimize-pdf-file-size.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Choose What the Optimizer Does | 4 |
| `Sample2.cs` | Optimize from Memory or from a File | 5 |
| `Sample3.cs` | Sizes Before and After | 5 |
| `Sample4.cs` | Code Sample - Reduce PDF File Size | 160 |

## Sample1.cs - Choose What the Optimizer Does

```csharp
PdfOptimizer pdfOptimizer = new PdfOptimizer();

// Also remove the page thumbnails and the data stored by other applications for their own use
pdfOptimizer.RemovePrivateData = true;
```

## Sample2.cs - Optimize from Memory or from a File

```csharp
// Byte array in, byte array out
byte[] optimizedPdfBytes = pdfOptimizer.Optimize(inputPdfBytes, null);

// File in, file out
pdfOptimizer.OptimizeToFile("merged.pdf", "merged-optimized.pdf", null);
```

## Sample3.cs - Sizes Before and After

```csharp
PdfOptimizationResult result = pdfOptimizer.Result;

long savedBytes = result.OriginalSize - result.OptimizedSize;
long savedPercent = result.OriginalSize > 0 ? savedBytes * 100 / result.OriginalSize : 0;
Console.WriteLine("Saved {0} bytes ({1}%)", savedBytes, savedPercent);
```

## Sample4.cs - Code Sample - Reduce PDF File Size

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
    public class ReducePdfFileSizeController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public ReducePdfFileSizeController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ReducePdfFileSize(ReducePdfFileSizeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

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

                outputFileName = Path.GetFileNameWithoutExtension(new Uri(model.PdfFileUrl).AbsolutePath);
            }

            // The password is needed only for a password-protected document
            string password = !string.IsNullOrEmpty(model.Password) ? model.Password : null;

            // Create the optimizer which reduces the size of existing PDF documents without changing how the pages look
            PdfOptimizer pdfOptimizer = new PdfOptimizer();

            // Store the objects of the document in compressed object streams
            pdfOptimizer.CompressObjects = model.CompressObjects;

            // Compress the streams the document stores without compression
            pdfOptimizer.CompressStreams = model.CompressStreams;

            // Keep a single copy of the images, fonts and other objects stored more than once
            pdfOptimizer.MergeDuplicates = model.MergeDuplicates;

            // Remove the data other applications stored in the document for their own use
            pdfOptimizer.RemovePrivateData = model.RemovePrivateData;

            // Optimize the PDF document in a memory buffer
            byte[] outPdfBuffer = pdfOptimizer.Optimize(inputPdfBytes, password);

            // The result gives the size of the document before and after the optimization
            PdfOptimizationResult result = pdfOptimizer.Result;

            if (model.Output == "Report")
            {
                // Write the optimization report
                long savedBytes = result.OriginalSize - result.OptimizedSize;
                long savedPercent = result.OriginalSize > 0 ? savedBytes * 100 / result.OriginalSize : 0;

                StringBuilder report = new StringBuilder();
                report.Append("PDF Optimization Report\r\n\r\n");
                report.Append("Original size: " + result.OriginalSize + " bytes\r\n");
                report.Append("Optimized size: " + result.OptimizedSize + " bytes\r\n");
                report.Append("Saved: " + savedBytes + " bytes (" + savedPercent + "%)\r\n");
                report.Append("Duplicates merged: " + result.DuplicatesMerged + "\r\n");
                report.Append("Streams compressed: " + result.StreamsCompressed + "\r\n");
                report.Append("Encryption removed: " + (result.EncryptionRemoved ? "Yes" : "No") + "\r\n");

                // Send the optimization report to the browser as a download
                byte[] reportBytes = Encoding.UTF8.GetBytes(report.ToString());
                return File(reportBytes, "text/plain; charset=utf-8", outputFileName + "_Optimization_Report.txt");
            }

            // Send the optimized PDF document to the browser as a download
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = outputFileName + "_Optimized.pdf";
            return fileResult;
        }

        private ReducePdfFileSizeViewModel SetViewModel()
        {
            var model = new ReducePdfFileSizeViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "ReducePdfFileSize".Length);

            model.PdfFileUrl = rootUrl + "/DemoFiles/Pdf/Unoptimized_Document.pdf";

            return model;
        }
    }
}
```
