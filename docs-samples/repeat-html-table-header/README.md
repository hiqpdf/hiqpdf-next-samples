# Repeat HTML Tables Header and Footer in PDF Pages

The HiQPdf Next HTML to PDF Converter provides the PdfDocumentControl.RepeatTableHeaderFooter property, which enables the automatic repetition of HTML table header (thead) and footer (tfoot) sections on each page when converting HTML to PDF. This is particularly useful for long tables that span multiple pages, ensuring that headers and footers remain visible throughout the document. The default value is false. An object of type PdfDocumentControl is accessible through the HtmlToPdf.Document property.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/repeat-html-table-header.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.html` | HTML Document with THEAD and TFOOT to Repeat | 1848 |
| `Sample2.cs` | Demo Source Code | 81 |

## Sample1.html - HTML Document with THEAD and TFOOT to Repeat

A HTML page of 1848 lines; see the file [`Sample1.html`](Sample1.html).

## Sample2.cs - Demo Source Code

```csharp
using System;
using System.IO;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class AutoRepeatHtmlHeaderAndFooterController : Controller
    {
        IWebHostEnvironment m_hostingEnvironment;

        public AutoRepeatHtmlHeaderAndFooterController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        // GET: AutoRepeatHtmlHeaderAndFooter
        public ActionResult Index()
        {
            var model = SetViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertToPdf(AutoRepeatHtmlHeaderAndFooterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            // Create an HTML to PDF converter object with default settings
            HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

            // enable the HTML table header and footer repeat in PDF pages
            bool repeatTableHeaderFooter = model.RepeatTableHeaderFooter;
            htmlToPdfConverter.Document.RepeatTableHeaderFooter = repeatTableHeaderFooter;

            // convert HTML to PDF
            byte[] pdfBuffer = htmlToPdfConverter.ConvertHtmlToMemory(model.HtmlCode, model.BaseUrl);

            FileResult fileResult = new FileContentResult(pdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "AuoRepeatThead.pdf";

            return fileResult;
        }

        private AutoRepeatHtmlHeaderAndFooterViewModel SetViewModel()
        {
            var model = new AutoRepeatHtmlHeaderAndFooterViewModel();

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
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "AutoRepeatHtmlHeaderAndFooter".Length);

            model.HtmlCode = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoFiles/Html/AutoRepeatThead.html"));
            model.BaseUrl = rootUrl;

            return model;
        }
    }
}
```
