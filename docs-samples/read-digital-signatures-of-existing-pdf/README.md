# Read the Digital Signatures of Existing PDF

PdfEditor.GetSignatures returns the digital signatures and document time stamps of an existing PDF document opened with the PdfEditor class, from the first one added to the last. A PdfSignatureDetails object describes each of them: who signed, with which certificate, when, for what reason and where, together with two checks of the signed content.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/read-digital-signatures-of-existing-pdf.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Checks Made and Checks Left to You | 7 |
| `Sample2.cs` | What Each Signature Tells | 9 |
| `Sample3.cs` | Code Sample - Report the Signatures of a PDF File | 144 |

## Sample1.cs - Checks Made and Checks Left to You

```csharp
byte[] certificateData = signature.GetCertificate();
if (certificateData != null)
{
    // Trust, validity and revocation are checked by the application
    using X509Certificate2 certificate = new X509Certificate2(certificateData);
    Console.WriteLine("Certificate valid between {0} and {1}", certificate.NotBefore, certificate.NotAfter);
}
```

## Sample2.cs - What Each Signature Tells

```csharp
using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

foreach (PdfSignatureDetails signature in pdfEditor.GetSignatures())
{
    string signer = signature.IsDocumentTimestamp ? "document time stamp" : signature.SignerName;
    Console.WriteLine("Field {0}, {1}, time {2}, intact: {3}, whole document: {4}",
        signature.FieldName, signer, signature.TimestampTime ?? signature.SigningTime,
        signature.IsIntact, signature.CoversWholeDocument);
}
```

## Sample3.cs - Code Sample - Report the Signatures of a PDF File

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
    public class ReadPdfSignaturesController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public ReadPdfSignaturesController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ReadPdfSignatures(ReadPdfSignaturesViewModel model)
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

            // Load the PDF document. The password is needed only for a password-protected document
            string password = !string.IsNullOrEmpty(model.Password) ? model.Password : null;
            using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, password);

            // Read the digital signatures and the document time stamps of the PDF document
            PdfSignatureDetails[] signatures = pdfEditor.GetSignatures();

            // Write the details of each signature
            StringBuilder report = new StringBuilder();
            report.Append("PDF Signatures Report\r\n\r\n");
            report.Append("Signatures found: " + signatures.Length + "\r\n");
            foreach (PdfSignatureDetails signature in signatures)
            {
                report.Append("\r\n");
                report.Append("Signature field: " + signature.FieldName + "\r\n");
                report.Append("    Type: " + (signature.IsDocumentTimestamp ? "Document time stamp" : "Digital signature") + "\r\n");
                report.Append("    Signer: " + signature.SignerName + "\r\n");
                report.Append("    Certificate subject: " + signature.CertificateSubject + "\r\n");
                report.Append("    Certificate issuer: " + signature.CertificateIssuer + "\r\n");
                report.Append("    Signing time (UTC): " + (signature.SigningTime != null ? signature.SigningTime.Value.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss") : "") + "\r\n");
                report.Append("    Time stamp time (UTC): " + (signature.TimestampTime != null ? signature.TimestampTime.Value.ToUniversalTime().ToString("yyyy-MM-dd HH:mm:ss") : "") + "\r\n");
                report.Append("    Reason: " + signature.Reason + "\r\n");
                report.Append("    Location: " + signature.Location + "\r\n");
                // The signature covers the whole document when nothing was added to the document after signing
                report.Append("    Covers the whole document: " + (signature.CoversWholeDocument ? "Yes" : "No") + "\r\n");
                // The signed content is intact when it was not changed after signing
                report.Append("    Signed content is intact: " + (signature.IsIntact ? "Yes" : "No") + "\r\n");
            }

            // Send the signatures report to the browser as a download
            byte[] reportBytes = Encoding.UTF8.GetBytes(report.ToString());
            return File(reportBytes, "text/plain; charset=utf-8", outputFileName + "_Signatures.txt");
        }

        private ReadPdfSignaturesViewModel SetViewModel()
        {
            var model = new ReadPdfSignaturesViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "ReadPdfSignatures".Length);

            model.PdfFileUrl = rootUrl + "/DemoFiles/Pdf/Signed_Document.pdf";

            return model;
        }
    }
}
```
