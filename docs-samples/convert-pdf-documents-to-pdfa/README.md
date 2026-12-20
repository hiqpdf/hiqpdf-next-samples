# Convert Existing PDF to PDF/A

Use the PdfStandardConverter class when a PDF document you already have must be stored as PDF/A. The class reads the document and writes a new one that declares PDF/A conformance, carries an output color profile and has all its fonts inside the file. Fonts missing from the source file are taken from the fonts installed on the computer that runs the conversion, annotations that had no appearance are given one and a PDF 2.0 source is saved as PDF 1.7. Accessible documents keep their tags.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/convert-pdf-documents-to-pdfa.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Select the PDF/A Level | 4 |
| `Sample2.cs` | Run the Conversion | 5 |
| `Sample3.cs` | Inspect the Conversion Report | 12 |
| `Sample4.cs` | Code Sample - Convert Existing PDF to PDF/A | 162 |

## Sample1.cs - Select the PDF/A Level

```csharp
PdfStandardConverter pdfStandardConverter = new PdfStandardConverter();

// PDF/A-3b keeps the attached files; PDF/A-2b is used when the property is not set
pdfStandardConverter.PdfStandard = PdfStandard.PdfA3b;
```

## Sample2.cs - Run the Conversion

```csharp
// The source document from a byte array, the PDF/A document returned in memory
byte[] pdfABytes = pdfStandardConverter.Convert(inputPdfBytes, null);

// The source document from a file, the PDF/A document saved to another file
pdfStandardConverter.ConvertToFile("contract.pdf", "contract-pdfa.pdf", "open-password");
```

## Sample3.cs - Inspect the Conversion Report

```csharp
PdfStandardConversionResult result = pdfStandardConverter.Result;

Console.WriteLine("Standard: {0}", result.PdfStandard);
Console.WriteLine("Embedded fonts: {0}", string.Join(", ", result.FontsEmbedded));
Console.WriteLine("Removed attachments: {0}", string.Join(", ", result.AttachmentsRemoved));

if (result.HasRemainingIssues)
{
    // The converted document was returned but does not fully meet the standard
    foreach (string issue in result.RemainingIssues)
        Console.WriteLine("Issue: {0}", issue);
}
```

## Sample4.cs - Code Sample - Convert Existing PDF to PDF/A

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
    public class ConvertPdfToPdfAController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public ConvertPdfToPdfAController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ConvertPdfToPdfA(ConvertPdfToPdfAViewModel model)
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

            // Create the converter of existing PDF documents to PDF/A
            PdfStandardConverter pdfStandardConverter = new PdfStandardConverter();

            // The standard of the converted document: PDF/A-2b, PDF/A-3b, which also keeps the files attached
            // to the document, or PDF/A-3u, which also asks for every font to give the text of its characters
            pdfStandardConverter.PdfStandard = model.PdfStandard == "PdfA3b" ? PdfStandard.PdfA3b :
                model.PdfStandard == "PdfA3u" ? PdfStandard.PdfA3u : PdfStandard.PdfA2b;

            // Convert the PDF document to PDF/A in a memory buffer. The pages look the same after conversion
            byte[] outPdfBuffer = pdfStandardConverter.Convert(inputPdfBytes, password);

            // The result tells what the conversion changed in the document and what it could not bring to the standard
            PdfStandardConversionResult result = pdfStandardConverter.Result;

            if (model.Output == "Report")
            {
                // Write the conversion report
                StringBuilder report = new StringBuilder();
                report.Append("PDF/A Conversion Report\r\n\r\n");
                report.Append("Standard: " + (model.PdfStandard == "PdfA3b" ? "PDF/A-3b" : model.PdfStandard == "PdfA3u" ? "PDF/A-3u" : "PDF/A-2b") + "\r\n");
                report.Append("Fonts embedded: " + result.FontsEmbedded.Length + "\r\n");
                foreach (string fontName in result.FontsEmbedded)
                    report.Append("    " + fontName + "\r\n");
                report.Append("Fonts that could not be embedded: " + result.FontsNotEmbedded.Length + "\r\n");
                foreach (string fontName in result.FontsNotEmbedded)
                    report.Append("    " + fontName + "\r\n");
                report.Append("Actions removed: " + result.ActionsRemoved + "\r\n");
                report.Append("Annotations removed: " + result.AnnotationsRemoved + "\r\n");
                report.Append("Annotations that received an empty appearance: " + result.AnnotationsWithoutAppearance + "\r\n");
                report.Append("Attachments removed: " + result.AttachmentsRemoved.Length + "\r\n");
                foreach (string attachmentName in result.AttachmentsRemoved)
                    report.Append("    " + attachmentName + "\r\n");
                report.Append("Signatures removed: " + result.SignaturesRemoved + "\r\n");
                report.Append("Encryption removed: " + (result.EncryptionRemoved ? "Yes" : "No") + "\r\n");
                report.Append("Remaining issues: " + result.RemainingIssues.Length + "\r\n");
                foreach (string issue in result.RemainingIssues)
                    report.Append("    " + issue + "\r\n");

                // Send the conversion report to the browser as a download
                byte[] reportBytes = Encoding.UTF8.GetBytes(report.ToString());
                return File(reportBytes, "text/plain; charset=utf-8", outputFileName + "_PDFA_Report.txt");
            }

            // Send the PDF/A document to the browser as a download
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = outputFileName + "_PDFA.pdf";
            return fileResult;
        }

        private ConvertPdfToPdfAViewModel SetViewModel()
        {
            var model = new ConvertPdfToPdfAViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "ConvertPdfToPdfA".Length);

            model.PdfFileUrl = rootUrl + "/DemoFiles/Pdf/PDF_Form.pdf";

            return model;
        }
    }
}
```
