# Add Signature Fields from HTML Elements

A document that several people sign needs an empty signature field for each signer, placed where the layout shows the signature. HiQPdf HTML to PDF Converter and the PDF editor prepare such a document from a HTML page: the page marks the place of each signature with an element, the converter returns the page and the rectangle where the element was rendered and PdfEditor.AddSignatureField(PdfSignatureField) adds an empty signature field there. Each signer then fills in the field prepared for them with a digital signature that has the same field name, as described in the Digitally Sign Existing PDF topic and the signatures already in the document stay valid.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/add-signature-fields-from-html-elements.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Code Sample - Add Signature Fields from HTML Elements | 127 |

## Sample1.cs - Code Sample - Add Signature Fields from HTML Elements

```csharp
using System;
using System.IO;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class SignatureFieldsFromHtmlController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public SignatureFieldsFromHtmlController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertToPdf(SignatureFieldsFromHtmlViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            // create the HTML to PDF converter
            HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

            // The HTML elements that mark the place of the signature fields. Their position in the
            // PDF pages is available in HtmlElementsInfo after the conversion
            htmlToPdfConverter.HtmlElementsInfoSelector = model.SignatureFieldsSelector;

            // convert HTML code to a PDF memory buffer
            byte[] pdfBuffer = htmlToPdfConverter.ConvertHtmlToMemory(model.HtmlCode, model.BaseUrl);

            if (htmlToPdfConverter.HtmlElementsInfo == null || htmlToPdfConverter.HtmlElementsInfo.Elements.Count == 0)
                throw new Exception("No HTML element matches the selector " + model.SignatureFieldsSelector);

            // Add an empty signature field where each placeholder was rendered
            string firstFieldName = null;
            using (PdfEditor pdfEditor = new PdfEditor(pdfBuffer))
            {
                int fieldIndex = 1;
                foreach (HtmlElementInfo element in htmlToPdfConverter.HtmlElementsInfo.Elements)
                {
                    // The id of the placeholder is the name of the field. A digital signature with this
                    // field name is placed in the field
                    string fieldName = !string.IsNullOrEmpty(element.Id) ? element.Id : "Signature" + fieldIndex;
                    fieldIndex++;
                    if (firstFieldName == null)
                        firstFieldName = fieldName;

                    // The page and the rectangle where the placeholder was rendered
                    PdfRenderedRectangle renderedRectangle = element.RenderedRectangles[0];

                    pdfEditor.AddSignatureField(new PdfSignatureField(fieldName, renderedRectangle.PageNumber, renderedRectangle.Bounds));
                }

                pdfBuffer = pdfEditor.Save();
            }

            // Sign the first field. The other fields stay empty, each waiting for its signer; the
            // Digitally Sign Existing PDF demo signs them by field name
            if (model.SignFirstField)
            {
                string certificateFilePath = m_hostingEnvironment.ContentRootPath + "/wwwroot" + "/DemoFiles/Pfx/hiqpdf.pfx";

                PdfDigitalSignature digitalSignature = new PdfDigitalSignature(certificateFilePath, "hiqpdf");
                digitalSignature.FieldName = firstFieldName;
                digitalSignature.Reason = "Approved";
                digitalSignature.Location = "HiQPdf Office Computer";
                digitalSignature.ContactInfo = "Contact HiQPdf Software";

                using PdfEditor signingEditor = new PdfEditor(pdfBuffer, null, digitalSignature);

                // The appearance fills the rectangle of the field
                digitalSignature.AppearanceEnabled = true;
                digitalSignature.Appearance.Text = "Approved by HiQPdf Software";

                pdfBuffer = signingEditor.Save();
            }

            FileResult fileResult = new FileContentResult(pdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "SignatureFieldsFromHtml.pdf";

            return fileResult;
        }

        private SignatureFieldsFromHtmlViewModel SetViewModel()
        {
            var model = new SignatureFieldsFromHtmlViewModel();

            var contentRootPath = Path.Combine(m_hostingEnvironment.ContentRootPath, "wwwroot");

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(
                0, currentPageUrl.Length - "SignatureFieldsFromHtml".Length);

            model.HtmlCode = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoFiles/Html/Signature_Fields.html"));
            model.BaseUrl = rootUrl + "DemoFiles/Html/";

            return model;
        }
    }
}
```
