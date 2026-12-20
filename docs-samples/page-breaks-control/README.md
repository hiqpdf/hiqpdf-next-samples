# Control Page Breaks in PDF with CSS Attributes

Page breaks in the generated PDF document can be controlled using the following CSS properties:

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/page-breaks-control.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.html` | HTML Document with PDF Page Breaks Control | 830 |
| `Sample2.cs` | Demo Source Code | 79 |

## Sample1.html - HTML Document with PDF Page Breaks Control

A HTML page of 830 lines; see the file [`Sample1.html`](Sample1.html).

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
    public class PdfPageBreaksControlController : Controller
    {
        IWebHostEnvironment m_hostingEnvironment;

        public PdfPageBreaksControlController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        // GET: PdfPageBreaksControl
        public ActionResult Index()
        {
            var model = SetViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertToPdf(PdfPageBreaksControlViewModel model)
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

            // convert HTML to PDF
            byte[] pdfBuffer = htmlToPdfConverter.ConvertHtmlToMemory(model.HtmlCode, model.BaseUrl);

            FileResult fileResult = new FileContentResult(pdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "PageBreaksControl.pdf";

            return fileResult;
        }

        private PdfPageBreaksControlViewModel SetViewModel()
        {
            var model = new PdfPageBreaksControlViewModel();

            var contentRootPath = Path.Combine(m_hostingEnvironment.ContentRootPath, "wwwroot");

            var htmlFile = Path.Combine(contentRootPath, "DemoFiles", "Html", "PageBreaksControl.html");
            model.HtmlCode = System.IO.File.ReadAllText(htmlFile);

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "PdfPageBreaksControl".Length);

            model.BaseUrl = rootUrl;

            return model;
        }
    }
}
```
