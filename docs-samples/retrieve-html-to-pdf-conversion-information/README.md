# Retrieve HTML to PDF Conversion Information

After a conversion completes, the ConversionInfo property of HtmlToPdf holds a HtmlToPdfConversionInfo object with the number of pages generated from the HTML content, the pages of the table of contents and of the external PDF documents inserted before and after it, the total number of pages of the generated document and the zoom at which the HTML content was drawn.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/retrieve-html-to-pdf-conversion-information.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Conversion Information | 6 |
| `Sample2.cs` | Code Sample - Retrieve HTML to PDF Conversion Information | 148 |

## Sample1.cs - Conversion Information

```csharp
byte[] outPdfBuffer = htmlToPdfConverter.ConvertUrlToMemory(url);

HtmlToPdfConversionInfo conversionInfo = htmlToPdfConverter.ConversionInfo;
Console.WriteLine("Pages from HTML: {0}", conversionInfo.PagesFromHtml);
Console.WriteLine("Pages inserted before: {0}, after: {1}", conversionInfo.TotalPagesInsertedBefore, conversionInfo.ExternalPagesInsertedAfter);
Console.WriteLine("Total pages: {0}, zoom: {1}%", conversionInfo.TotalPages, conversionInfo.PrintZoom);
```

## Sample2.cs - Code Sample - Retrieve HTML to PDF Conversion Information

```csharp
using System;
using System.IO;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class RetrieveConversionInfoController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public RetrieveConversionInfoController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public ActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertHtmlToPdf(RetrieveConversionInfoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            // Create a HTML to PDF converter object with default settings
            HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

            // The pages of the table of contents are counted separately in the conversion information
            htmlToPdfConverter.Document.GenerateTableOfContents = model.GenerateTableOfContents;

            if (model.AddStartPdf)
            {
                // The pages of a PDF document added before the HTML content
                htmlToPdfConverter.Document.AddStartPdf(Path.Combine(GetDemoFilesPath(), "Pdf", "Letterhead.pdf"));
            }

            if (model.AddEndPdf)
            {
                // The pages of a PDF document added after the HTML content
                htmlToPdfConverter.Document.AddEndPdf(Path.Combine(GetDemoFilesPath(), "Pdf", "PDF_Form.pdf"));
            }

            // The buffer to receive the generated PDF document
            byte[] outPdfBuffer = null;

            if (model.UrlOrHtmlCode == "ConvertUrl")
            {
                string url = model.Url;

                // Convert the HTML page given by an URL to a PDF document in a memory buffer
                outPdfBuffer = htmlToPdfConverter.ConvertUrlToMemory(url);
            }
            else
            {
                string htmlString = model.HtmlCode;
                string baseUrl = model.BaseUrl;

                // Convert a HTML string with a base URL to a PDF document in a memory buffer
                outPdfBuffer = htmlToPdfConverter.ConvertHtmlToMemory(htmlString, baseUrl);
            }

            // The information is available after the conversion; it is written in a page of the generated document
            HtmlToPdfConversionInfo conversionInfo = htmlToPdfConverter.ConversionInfo;

            StringBuilder infoText = new StringBuilder();
            infoText.Append("Pages generated from the HTML content: ").Append(conversionInfo.PagesFromHtml).Append('\n');
            infoText.Append("Pages of the table of contents inserted before the HTML content: ").Append(conversionInfo.TocPagesInsertedBefore).Append('\n');
            infoText.Append("Pages of external PDF documents inserted before the HTML content: ").Append(conversionInfo.ExternalPagesInsertedBefore).Append('\n');
            infoText.Append("Total pages inserted before the HTML content: ").Append(conversionInfo.TotalPagesInsertedBefore).Append('\n');
            infoText.Append("Pages inserted after the HTML content: ").Append(conversionInfo.ExternalPagesInsertedAfter).Append('\n');
            infoText.Append("Total pages of the generated document: ").Append(conversionInfo.TotalPages).Append('\n');
            infoText.Append("Zoom at which the HTML content was drawn: ").Append(conversionInfo.PrintZoom.ToString("0.##")).Append('%').Append('\n');

            if (model.InfoPagePosition != "None")
            {
                using PdfEditor pdfEditor = new PdfEditor(outPdfBuffer, null);

                int infoPageNumber = model.InfoPagePosition == "Start"
                    ? pdfEditor.InsertPage(1, PdfPageSize.A4, PdfPageOrientation.Portrait)
                    : pdfEditor.AddPage(PdfPageSize.A4, PdfPageOrientation.Portrait);

                PdfBaseFont baseFont = PdfFontManager.CreateBaseFont(Path.Combine(GetDemoFontsPath(), "DejaVuSerif.ttf"));
                PdfFont titleFont = PdfFontManager.CreateFont(baseFont, 14f, PdfFontStyle.Bold, PdfColor.DarkBlue);
                PdfFont textFont = PdfFontManager.CreateFont(baseFont, 10f, PdfFontStyle.Normal, PdfColor.Black);

                pdfEditor.AddText(infoPageNumber, new PdfTextElement("HTML to PDF Conversion Information", titleFont) { X = 40, Y = 40 });
                pdfEditor.AddText(infoPageNumber, new PdfTextElement(infoText.ToString(), textFont) { X = 40, Y = 70, Width = 515 });
                pdfEditor.AddText(infoPageNumber, new PdfTextElement("This page was added to the generated document after the conversion and is not counted above.", textFont)
                {
                    X = 40,
                    Y = 200,
                    Width = 515
                });

                outPdfBuffer = pdfEditor.Save();
            }

            // Send the PDF file to browser
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "RetrieveConversionInfo.pdf";

            return fileResult;
        }

        private RetrieveConversionInfoViewModel SetViewModel()
        {
            var model = new RetrieveConversionInfoViewModel();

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
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "RetrieveConversionInfo".Length);

            model.HtmlCode = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoFiles/Html/Table_of_Contents.html"));
            model.BaseUrl = rootUrl + "DemoFiles/Html/";

            return model;
        }

        private string GetDemoFilesPath() => m_hostingEnvironment.ContentRootPath + "/wwwroot" + "/DemoFiles/";
        private string GetDemoFontsPath() => Path.Combine(GetDemoFilesPath(), "Fonts");
    }
}
```
