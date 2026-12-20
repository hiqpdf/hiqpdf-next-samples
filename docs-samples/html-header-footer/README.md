# Add HTML in Header and Footer with Page Numbers

HiQPdf HTML to PDF Converter offers great control over headers and footers. You can add any valid HTML markup and elements to the header and footer, using the template variables {page_number} and {total_pages} for page numbering.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/html-header-footer.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Page Numbering Options | 6 |
| `Sample2.cs` | Rendering Callback | 2 |
| `Sample3.cs` | Code Sample - Add HTML with Page Numbers in Header and Footer | 254 |
| `Sample4.html` | Header HTML Template | 25 |
| `Sample5.html` | Footer HTML Template | 25 |

## Sample1.cs - Page Numbering Options

```csharp
PdfHtmlHeaderFooter footer = htmlToPdfConverter.Document.PdfHtmlFooter;
footer.PageNumberOffset = 10;
footer.TotalPagesOffset = 10;
footer.PageCounterFontScale = 1.2f;
footer.PageNumbersFont = PdfFontManager.CreateBaseFont(fontFilePath);
footer.ShowOnlyInHtmlToPdfPages = false;
```

## Sample2.cs - Rendering Callback

```csharp
// The footer is skipped in the third page
footer.OnPageRendering = placement => placement.DocumentPageNumber != 3;
```

## Sample3.cs - Code Sample - Add HTML with Page Numbers in Header and Footer

```csharp
using System;
using System.IO;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class PdfHeadersAndFootersController : Controller
    {
        IWebHostEnvironment m_hostingEnvironment;
        public PdfHeadersAndFootersController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public ActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertToPdf(PdfHeadersAndFootersViewModel model)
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

            bool headerEnabled = model.HeaderEnabled;
            if (headerEnabled)
            {
                // Set the header HTML from a URL or from an HTML string
                bool headerHtmlFromUrl = model.HeaderHtmlSource == "Url";
                if (headerHtmlFromUrl)
                {
                    string headerUrl = model.HeaderUrlTextBox;

                    htmlToPdfConverter.Document.PdfHtmlHeader.HtmlSourceUrl = headerUrl;
                }
                else
                {
                    string headerHtml = model.HeaderHtmlTextBox;
                    string headerHtmlBaseUrl = model.HeaderHtmlBaseUrlTextBox;

                    htmlToPdfConverter.Document.PdfHtmlHeader.Html = headerHtml;
                    htmlToPdfConverter.Document.PdfHtmlHeader.HtmlBaseUrl = headerHtmlBaseUrl;
                }

                // Enable automatic height adjustment based on header HTML content
                bool autoSizeHeaderContentHeight = model.AutoSizeHeaderContentHeight;
                htmlToPdfConverter.Document.PdfHtmlHeader.AutoSizeContentHeight = autoSizeHeaderContentHeight;

                // Set the minimum and maximum content height used when AutoSizeContentHeight is enabled
                htmlToPdfConverter.Document.PdfHtmlHeader.MinContentHeight = model.HeaderMinContentHeight;
                htmlToPdfConverter.Document.PdfHtmlHeader.MaxContentHeight = model.HeaderMaxContentHeight;

                // Set a fixed height for the header if AutoResizeHeight is disabled
                if (model.HeaderHeight.HasValue)
                {
                    int headerHeight = model.HeaderHeight.Value;
                    htmlToPdfConverter.Document.PdfHtmlHeader.Height = headerHeight;
                }

                // If AutoResizeHeight is enabled and both Height and FitHeight are set,
                // the content may be scaled down to fit the specified height
                bool fitHeaderHeight = model.FitHeaderHeight;
                htmlToPdfConverter.Document.PdfHtmlHeader.FitHeight = fitHeaderHeight;

                // Enable automatic top margin adjustment in the PDF based on the header
                bool autoResizeTopMargin = model.AutoResizeTopMargin;
                htmlToPdfConverter.Document.PdfHtmlHeader.AutoResizePdfMargins = autoResizeTopMargin;

                // Set header visibility on specific PDF pages: first page, odd-numbered pages and even-numbered pages
                htmlToPdfConverter.Document.PdfHtmlHeader.ShowInFirstPage = model.ShowHeaderInFirstPage;
                htmlToPdfConverter.Document.PdfHtmlHeader.ShowInOddPages = model.ShowHeaderInOddPages;
                htmlToPdfConverter.Document.PdfHtmlHeader.ShowInEvenPages = model.ShowHeaderInEvenPages;

                // Reserve space for the header on all pages, regardless of visibility
                // If false, the document will be rendered using print styles instead of screen styles
                htmlToPdfConverter.Document.PdfHtmlHeader.ReserveSpaceAlways = model.ReserveHeaderSpace;

                // Optimize the header rendering time by providing a hint if the HTML template contains variables such as { page_number} or { total_pages}
                htmlToPdfConverter.Document.PdfHtmlHeader.SkipVariablesParsing = model.SkipHeaderVariablesParsing;

                // Optionally set additional time to wait for the asynchronous header HTML content before rendering
                if (model.HeaderConversionDelay.HasValue)
                    htmlToPdfConverter.Document.PdfHtmlHeader.WaitBeforeConvert = model.HeaderConversionDelay.Value;
            }

            bool footerEnabled = model.FooterEnabled;
            if (footerEnabled)
            {
                // Set the footer HTML from a URL or from an HTML string
                bool footerHtmlFromUrl = model.FooterHtmlSource == "Url";
                if (footerHtmlFromUrl)
                {
                    string footerUrl = model.FooterUrlTextBox;

                    htmlToPdfConverter.Document.PdfHtmlFooter.HtmlSourceUrl = footerUrl;
                }
                else
                {
                    string footerHtml = model.FooterHtmlTextBox;
                    string footerHtmlBaseUrl = model.FooterHtmlBaseUrlTextBox;

                    htmlToPdfConverter.Document.PdfHtmlFooter.Html = footerHtml;
                    htmlToPdfConverter.Document.PdfHtmlFooter.HtmlBaseUrl = footerHtmlBaseUrl;
                }

                // Enable automatic height adjustment based on footer HTML content
                bool autoSizeFooterContentHeight = model.AutoSizeFooterContentHeight;
                htmlToPdfConverter.Document.PdfHtmlFooter.AutoSizeContentHeight = autoSizeFooterContentHeight;

                // Set the minimum and maximum content height used when AutoSizeContentHeight is enabled
                htmlToPdfConverter.Document.PdfHtmlFooter.MinContentHeight = model.FooterMinContentHeight;
                htmlToPdfConverter.Document.PdfHtmlFooter.MaxContentHeight = model.FooterMaxContentHeight;

                // Set a fixed height for the footer if AutoResizeHeight is disabled
                if (model.FooterHeight.HasValue)
                {
                    int footerHeight = model.FooterHeight.Value;
                    htmlToPdfConverter.Document.PdfHtmlFooter.Height = footerHeight;
                }

                // If AutoResizeHeight is enabled and both Height and FitHeight are set,
                // the content may be scaled down to fit the specified height
                bool fitFooterHeight = model.FitFooterHeight;
                htmlToPdfConverter.Document.PdfHtmlFooter.FitHeight = fitFooterHeight;

                // Enable automatic bottom margin adjustment in the PDF based on the footer
                bool autoResizeBottomMargin = model.AutoResizeBottomMargin;
                htmlToPdfConverter.Document.PdfHtmlFooter.AutoResizePdfMargins = autoResizeBottomMargin;

                // Set footer visibility on specific PDF pages: first page, odd-numbered pages and even-numbered pages
                htmlToPdfConverter.Document.PdfHtmlFooter.ShowInFirstPage = model.ShowFooterInFirstPage;
                htmlToPdfConverter.Document.PdfHtmlFooter.ShowInOddPages = model.ShowFooterInOddPages;
                htmlToPdfConverter.Document.PdfHtmlFooter.ShowInEvenPages = model.ShowFooterInEvenPages;

                // Reserve space for the footer on all pages, regardless of visibility
                // If false, the document will be rendered using print styles instead of screen styles
                htmlToPdfConverter.Document.PdfHtmlFooter.ReserveSpaceAlways = model.ReserveFooterSpace;

                // Optimize the footer rendering time by providing a hint if the HTML template contains variables such as { page_number} or { total_pages}
                htmlToPdfConverter.Document.PdfHtmlFooter.SkipVariablesParsing = model.SkipFooterVariablesParsing;

                // Optionally set additional time to wait for the asynchronous footer HTML content before rendering
                if (model.FooterConversionDelay.HasValue)
                    htmlToPdfConverter.Document.PdfHtmlFooter.WaitBeforeConvert = model.FooterConversionDelay.Value;
            }

            // The page numbering options apply to the header and to the footer
            PdfHtmlTemplate[] templates = { htmlToPdfConverter.Document.PdfHtmlHeader, htmlToPdfConverter.Document.PdfHtmlFooter };
            foreach (PdfHtmlTemplate template in templates)
            {
                // Offsets added to the page number and to the total number of pages written in place of the
                // {page_number} and {total_pages} placeholders
                template.PageNumberOffset = model.PageNumberOffset;
                template.TotalPagesOffset = model.TotalPagesOffset;

                // A zoom applied to the font of the page number placeholders, from 0.1 to 2
                template.PageCounterFontScale = model.PageCounterFontScale;

                if (model.UsePageNumbersFont)
                {
                    // The font of the text written in place of the placeholders; the bold, italic and bold italic
                    // variants can be given separately and default to this font
                    template.PageNumbersFont = PdfFontManager.CreateBaseFont(Path.Combine(m_hostingEnvironment.ContentRootPath,
                        "wwwroot", "DemoFiles", "Fonts", "DejaVuSerif.ttf"));
                }

                // The template is rendered only in the pages generated from HTML or in all the pages of the document,
                // including the table of contents and the PDF documents inserted before and after the HTML content
                template.ShowOnlyInHtmlToPdfPages = model.ShowOnlyInHtmlToPdfPages;

                // The pages inserted before and after the HTML content are counted in the page numbers
                template.CountStartPages = model.CountStartPages;
                template.CountEndPages = model.CountEndPages;
                template.CountTocPages = model.CountTocPages;

                if (model.SkipPagesWithCallback)
                {
                    // The callback decides for each page if the template is rendered; it receives the placement of the
                    // template in the page. The template is skipped in the third page here
                    template.OnPageRendering = placement => placement.DocumentPageNumber != 3;
                }
            }

            if (model.AddStartAndEndPdf)
            {
                // PDF documents inserted before and after the HTML content
                string pdfFilesPath = Path.Combine(m_hostingEnvironment.ContentRootPath, "wwwroot", "DemoFiles", "Pdf");
                htmlToPdfConverter.Document.AddStartPdf(Path.Combine(pdfFilesPath, "Letterhead.pdf"));
                htmlToPdfConverter.Document.AddEndPdf(Path.Combine(pdfFilesPath, "Letterhead.pdf"));
            }

            if (model.AddTableOfContents)
            {
                // A table of contents inserted before the HTML content
                htmlToPdfConverter.Document.GenerateTableOfContents = true;
            }

            // Convert the HTML page to a PDF document in a memory buffer
            byte[] outPdfBuffer = htmlToPdfConverter.ConvertUrlToMemory(model.Url);

            // Send the PDF file to browser
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "HTML_in_Footer_Footer.pdf";

            return fileResult;
        }

        private PdfHeadersAndFootersViewModel SetViewModel()
        {
            var model = new PdfHeadersAndFootersViewModel();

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
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "PdfHeadersAndFooters".Length);

            model.HeaderHtmlTextBox = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoFiles/Html/Header_HTML.html"));
            model.FooterHtmlTextBox = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoFiles/Html/Footer_HTML.html"));
            model.HeaderHtmlBaseUrlTextBox = rootUrl + "DemoFiles/Html/";
            model.HeaderUrlTextBox = rootUrl + "DemoFiles/Html/Header_HTML.html";
            model.FooterHtmlBaseUrlTextBox = rootUrl + "DemoFiles/Html/";
            model.FooterUrlTextBox = rootUrl + "DemoFiles/Html/Footer_HTML.html";

            return model;
        }
    }
}
```

## Sample4.html - Header HTML Template

```html
<!DOCTYPE html>
<html>
<head>
    <title>Header HTML with Page Numbers</title>
    <link href="styles/webfonts.css" type="text/css" rel="stylesheet">
</head>
<body style="font-family: Verdana, sans-serif; font-size: 16px">
    <table style="width: 100%">
        <tr>
            <td style=" font-size:18px; font-weight: bold; color: navy">Header HTML with Page Numbers</td>
            <td rowspan="2">
                <a href="http://www.hiqpdf.com">
                    <img style="float: right; height: 50px" src="Images/HiQPdfLogo.jpg" />
                </a>
            </td>
            <td rowspan="2" style="width: 5px"></td>
        </tr>
        <tr>
            <td>
                <span style="font-size: 16px">Page <span style="color:blue">{page_number}</span> of <span style="color:green">{total_pages}</span> pages</span>
            </td>
        </tr>
    </table>
</body>
</html>
```

## Sample5.html - Footer HTML Template

```html
<!DOCTYPE html>
<html>
<head>
    <title>Footer HTML with Page Numbers</title>
    <link href="styles/webfonts.css" type="text/css" rel="stylesheet">
</head>
<body style="font-family: Verdana, sans-serif; font-size: 16px">
    <table style="width: 100%">
        <tr>
            <td style=" font-size:18px; font-weight: bold; color: navy">Footer HTML with Page Numbers</td>
            <td rowspan="2">
                <a href="http://www.hiqpdf.com">
                    <img style="float: right; height: 50px" src="Images/HiQPdfLogo.jpg" />
                </a>
            </td>
            <td rowspan="2" style="width: 5px"></td>
        </tr>
        <tr>
            <td>
                <span style="font-size: 16px">Page <span style="color:blue">{page_number}</span> of <span style="color:green">{total_pages}</span> pages</span>
            </td>
        </tr>
    </table>
</body>
</html>
```
