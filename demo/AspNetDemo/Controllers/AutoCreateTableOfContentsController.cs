using HiQPdf.Next;
using HiQPdf_Next_AspNetDemo.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;
using System.IO;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class AutoCreateTableOfContentsController : Controller
    {
        IWebHostEnvironment m_hostingEnvironment;

        public AutoCreateTableOfContentsController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertToPdf(AutoCreateTableOfContentsViewModel model)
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

            // set if a table of contents is automatically created in the PDF document from HTML heading tags
            htmlToPdfConverter.Document.GenerateTableOfContents = model.GenerateToc;

            // set if the table of contents is rendered inline inside a DIV element with 'html-to-pdf-toc' ID
            htmlToPdfConverter.Document.TableOfContents.Inline = model.InlineToc;

            // set if the browser capabilities are used when creating the table of contents
            // this option does not have effect if the table of contents is inline
            htmlToPdfConverter.Document.TableOfContents.UseBrowserMode = model.UseBrowserMode;

            // set if the page numbers from table of contents are displyed
            htmlToPdfConverter.Document.TableOfContents.AddPageNumbers = model.AddPageNumbers;

            // set if the TOC pages are included in the page numbers displayed in the TOC
            // this option is not applicable to the inline table of contents
            htmlToPdfConverter.Document.TableOfContents.CountTocPages = model.CountTocPages;

            // set if the pages of the PDF documents inserted before the HTML content are included in the page numbers
            // displayed in the TOC. CountTocAndExternalPages sets both flags at once
            htmlToPdfConverter.Document.TableOfContents.CountStartPages = model.CountStartPages;

            if (model.AddStartPdf)
            {
                // a PDF document inserted before the table of contents, to show the effect of the start pages counting
                htmlToPdfConverter.Document.AddStartPdf(Path.Combine(m_hostingEnvironment.ContentRootPath,
                    "wwwroot", "DemoFiles", "Pdf", "Letterhead.pdf"));
            }

            if (model.UsePageNumbersFont)
            {
                // the font of the page numbers written in the table of contents; the bold, italic and bold italic
                // variants can be given separately and default to this font
                htmlToPdfConverter.Document.TableOfContents.PageNumbersFont = PdfFontManager.CreateBaseFont(
                    Path.Combine(m_hostingEnvironment.ContentRootPath, "wwwroot", "DemoFiles", "Fonts", "DejaVuSerif.ttf"));
            }

            // set an offset to be applied to all page numbers in the table of contents
            // this option does not have effect if the table of contents is inline
            htmlToPdfConverter.Document.TableOfContents.PageNumbersOffset = model.PageNumbersOffset;

            // set the table of contents title
            htmlToPdfConverter.Document.TableOfContents.Title = model.TocTitle;

            // optionally select the elements of each level of the table of contents with CSS selectors, the first selector
            // for the level 1 entries, the second one for the level 2 entries and so on; when not set the H1 to H6 tags give the entries
            if (!string.IsNullOrWhiteSpace(model.TocSelectors))
                htmlToPdfConverter.Document.TableOfContents.HeadingSelectors = model.TocSelectors.Replace("\r", "").Split('\n');

            // set a custom CSS style for the table of contents
            // a default style is applied if this property is not set
            htmlToPdfConverter.Document.TableOfContents.Style = model.TocStyle;

            // set browser height if specified, otherwise use the default
            if (model.BrowserHeight.HasValue)
                htmlToPdfConverter.BrowserHeight = model.BrowserHeight.Value;

            // Set an additional delay, in seconds, to wait for asynchronous content after the initial load
            // The default value is 0
            htmlToPdfConverter.WaitBeforeConvert = model.WaitTime;

            // Set the maximum time, in seconds, to wait for the HTML page to load
            // The default value is 120 seconds
            htmlToPdfConverter.HtmlLoadedTimeout = model.LoadHtmlTimeout;

            // Set the PDF page margins in points. The default is 0
            htmlToPdfConverter.Document.Margins = new PdfMargins(
                        model.LeftMargin, model.RightMargin,
                        model.TopMargin, model.BottomMargin);

            // Set the page layout: how the width at which the HTML is laid out relates to the PDF page width
            PdfPageSize pageSize = GetSelectedPageSize(model.PageSize);
            PdfPageOrientation pageOrientation = GetSelectedPageOrientation(model.PageOrientation);

            switch (model.PageLayout)
            {
                case "FitBrowserWindowToPage":
                    // Fixed page size: the HTML is laid out as in a browser window of the given width and the result
                    // is scaled to the content width of the page, so a responsive site keeps its desktop layout.
                    // This is the default layout of the converter, with an A4 page and a 1024 pixel window
                    htmlToPdfConverter.FitBrowserWindowToPage(pageSize, pageOrientation, windowWidth: model.BrowserWidth);
                    break;

                case "LayoutAtPageWidth":
                    // Fixed page size: the HTML is laid out at the content width of the page, one CSS pixel
                    // being 0.75 points. For HTML templates designed for the paper size
                    htmlToPdfConverter.LayoutAtPageWidth(pageSize, pageOrientation);
                    break;

                default:
                    // The PDF page width follows the browser window width and the HTML is drawn 1:1;
                    // the page height comes from the page size and the orientation
                    htmlToPdfConverter.PageWidthFromBrowserWindow(model.BrowserWidth, singlePage: false, zoom: model.BrowserZoom);
                    htmlToPdfConverter.Document.PageSize = pageSize;
                    htmlToPdfConverter.Document.PageOrientation = pageOrientation;
                    break;
            }

            // convert HTML to PDF
            byte[] pdfBuffer = null;

            if (model.UrlOrHtmlCode == "ConvertUrl")
            {
                // convert URL to a PDF memory buffer
                string url = model.Url;

                pdfBuffer = htmlToPdfConverter.ConvertUrlToMemory(url);
            }
            else
            {
                // convert HTML code
                string htmlCode = model.HtmlCode;
                string baseUrl = model.BaseUrl;

                // convert HTML code to a PDF memory buffer
                pdfBuffer = htmlToPdfConverter.ConvertHtmlToMemory(htmlCode, baseUrl);
            }

            FileResult fileResult = new FileContentResult(pdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "AutoCreateTableOfContents.pdf";

            return fileResult;
        }

        private PdfPageSize GetSelectedPageSize(string pageSize)
        {
            switch (pageSize)
            {
                case "A0":
                    return PdfPageSize.A0;
                case "A1":
                    return PdfPageSize.A1;
                case "A10":
                    return PdfPageSize.A10;
                case "A2":
                    return PdfPageSize.A2;
                case "A3":
                    return PdfPageSize.A3;
                case "A4":
                    return PdfPageSize.A4;
                case "A5":
                    return PdfPageSize.A5;
                case "A6":
                    return PdfPageSize.A6;
                case "A7":
                    return PdfPageSize.A7;
                case "A8":
                    return PdfPageSize.A8;
                case "A9":
                    return PdfPageSize.A9;
                case "ArchA":
                    return PdfPageSize.ArchA;
                case "ArchB":
                    return PdfPageSize.ArchB;
                case "ArchC":
                    return PdfPageSize.ArchC;
                case "ArchD":
                    return PdfPageSize.ArchD;
                case "ArchE":
                    return PdfPageSize.ArchE;
                case "B0":
                    return PdfPageSize.B0;
                case "B1":
                    return PdfPageSize.B1;
                case "B2":
                    return PdfPageSize.B2;
                case "B3":
                    return PdfPageSize.B3;
                case "B4":
                    return PdfPageSize.B4;
                case "B5":
                    return PdfPageSize.B5;
                case "Flsa":
                    return PdfPageSize.Flsa;
                case "HalfLetter":
                    return PdfPageSize.HalfLetter;
                case "Ledger":
                    return PdfPageSize.Ledger;
                case "Legal":
                    return PdfPageSize.Legal;
                case "Letter":
                    return PdfPageSize.Letter;
                case "Letter11x17":
                    return PdfPageSize.Letter11x17;
                case "Note":
                    return PdfPageSize.Note;
                default:
                    return PdfPageSize.A4;
            }
        }

        private PdfPageOrientation GetSelectedPageOrientation(string pageOrientation)
        {
            return pageOrientation == "Portrait" ?
                PdfPageOrientation.Portrait : PdfPageOrientation.Landscape;
        }

        private AutoCreateTableOfContentsViewModel SetViewModel()
        {
            var model = new AutoCreateTableOfContentsViewModel();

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
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "AutoCreateTableOfContents".Length);

            model.HtmlCode = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoFiles/Html/Table_of_Contents.html"));
            model.BaseUrl = rootUrl + "DemoFiles/Html/";
            model.TocStyle = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoFiles/Html/TOC_Style.css"));

            return model;
        }
    }
}
