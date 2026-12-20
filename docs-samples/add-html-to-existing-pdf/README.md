# Add HTML to Existing PDF

The PdfEditor class renders HTML content in the pages of a loaded document with PdfEditor.AddHtml(Int32, PdfHtmlElement), or asynchronously with PdfEditor.AddHtmlAsync(Int32, PdfHtmlElement, CancellationToken), which take the number of the page where the content starts and a PdfHtmlElement, the element described in the Create PDF Documents with HTML Content topic. The content starts at the position given by the element, relative to the top left corner of the page, and continues on the next pages when it does not fit, between the continuation margins of the element. The links and the form fields of the content are kept and the outline generated from the HTML headings joins the bookmarks of the document. In a tagged document, like a PDF/UA document, the content is rendered with the standard of the document and its structure joins the structure tree of the document.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/add-html-to-existing-pdf.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Position, Width and Continuation | 17 |
| `Sample2.cs` | Position, Width and Continuation | 8 |
| `Sample3.cs` | Converter Settings and Element Positions | 10 |
| `Sample4.cs` | Code Sample - Add HTML to Existing PDF | 257 |

## Sample1.cs - Position, Width and Continuation

```csharp
using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

PdfHtmlElement htmlElement = new PdfHtmlElement(htmlString, baseUrl)
{
    X = 36,
    Y = 120,
    Width = 523,
    // The pages where the content continues are inserted after the first page
    InsertContinuationPages = true,
    ContinuationTopMargin = 72,
    ContinuationBottomMargin = 72
};
PdfHtmlRenderInfo htmlRenderInfo = pdfEditor.AddHtml(1, htmlElement);

// The elements added after the content go below it, in its last page
int lastPage = htmlRenderInfo.LastPageNumber;
float crtYPos = htmlRenderInfo.LastPageRectangle.Bounds.Bottom + 15;
```

## Sample2.cs - Position, Width and Continuation

```csharp
PdfHtmlElement narrowHtmlElement = new PdfHtmlElement("<p style='font-size:12px'>Text at its CSS size</p>", null)
{
    X = 36,
    Y = crtYPos,
    Width = 200,
    // Laid out in a window 200 points wide and rendered without scaling
    LayoutAtElementWidth = true
};
```

## Sample3.cs - Converter Settings and Element Positions

```csharp
htmlElement.Converter.MediaType = "print";
htmlElement.Converter.Document.GenerateDocumentOutline = true;
htmlElement.HtmlElementsInfoSelector = "h1, h2";

PdfHtmlRenderInfo htmlRenderInfo = pdfEditor.AddHtml(1, htmlElement);
foreach (HtmlElementInfo elementInfo in htmlRenderInfo.HtmlElementsInfo.Elements)
{
    foreach (PdfRenderedRectangle rectangle in elementInfo.RenderedRectangles)
        Console.WriteLine("{0} on page {1} at {2}", elementInfo.TagName, rectangle.PageNumber, rectangle.Bounds);
}
```

## Sample4.cs - Code Sample - Add HTML to Existing PDF

```csharp
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class AddHtmlToExistingPdfController : Controller
    {
        // The area of the letterhead pages left free by their header and footer
        private const int leftMargin = 36;
        private const int topMargin = 90;
        private const int bottomMargin = 70;
        // The content area of the pages inside the demo margins, from the size of the first page of the loaded document
        private int contentWidth;

        private readonly IWebHostEnvironment m_hostingEnvironment;

        public AddHtmlToExistingPdfController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditPdf(AddHtmlToExistingPdfViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            byte[] inputPdfBytes = null;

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
            }
            else
            {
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
            }

            string password = string.IsNullOrEmpty(model.OwnerPassword) ? model.UserPassword : model.OwnerPassword;
            using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, password);

            PdfPageInfo firstPageInfo = pdfEditor.GetPdfPageInfo(1);
            // A rotation of 90 or 270 degrees swaps the width and the height of the page as it is displayed
            bool firstPageTurned = firstPageInfo.Rotation % 180 != 0;
            contentWidth = (int)(firstPageTurned ? firstPageInfo.PageSize.Height : firstPageInfo.PageSize.Width) - 2 * leftMargin;

            string fontFilePath = Path.Combine(GetDemoFontsPath(), "DejaVuSerif.ttf");
            PdfBaseFont baseFont = PdfFontManager.CreateBaseFont(fontFilePath);
            PdfFont titleFont = PdfFontManager.CreateFont(baseFont, 16f, PdfFontStyle.Bold, PdfColor.DarkBlue);
            PdfFont textFont = PdfFontManager.CreateFont(baseFont, 10f, PdfFontStyle.Normal, PdfColor.Black);
            PdfFont smallFont = PdfFontManager.CreateFont(baseFont, 8f, PdfFontStyle.Normal, PdfColor.DarkGray);

            // The title and the HTML content go to the first page of the document, below its header
            int currentPage = 1;
            int crtYPos = topMargin;

            PdfTextElement titleElement = new PdfTextElement("HTML Content in an Existing PDF Document", titleFont)
            {
                X = leftMargin,
                Y = crtYPos,
                Width = contentWidth,
                Alignment = PdfTextAlignment.Center
            };
            titleElement.Accessibility.StructureType = PdfStructureType.Heading1;
            var titleInfo = pdfEditor.AddText(currentPage, titleElement);
            currentPage = titleInfo.LastPageRectangle.PageNumber;
            crtYPos = (int)titleInfo.LastPageRectangle.Bounds.Bottom + 15;

            // A page added after the pages of the document: the content continues over it and over the pages before
            // it, or the pages where the content continues are inserted before them and they keep their content, as
            // the option asks
            int pageAfterContent = pdfEditor.AddPage();
            pdfEditor.AddText(pageAfterContent, new PdfTextElement("The page that followed the HTML content", smallFont)
            {
                X = leftMargin,
                Y = topMargin
            });

            // The HTML content rendered from the given position of the page, relative to the top left corner of the
            // page. The pages of an edited document have no margins, so the continuation margins give the area of the
            // pages where the content continues
            PdfHtmlElement htmlElement = model.UrlOrHtmlCode == "ConvertUrl"
                ? new PdfHtmlElement(model.Url)
                : new PdfHtmlElement(model.HtmlCode ?? string.Empty, model.BaseUrl);
            htmlElement.X = leftMargin + model.ElementX;
            // The content starts at the given distance below the title
            htmlElement.Y = crtYPos + model.ElementY;
            // 0 extends the content to the right edge of the page
            htmlElement.Width = model.ElementWidth;
            // The pages where the content continues are inserted after the current one, so the pages that follow in
            // the document keep their content; when false, the content continues on the following pages of the document
            htmlElement.InsertContinuationPages = model.InsertContinuationPages;
            htmlElement.ContinuationTopMargin = topMargin;
            htmlElement.ContinuationBottomMargin = bottomMargin;

            // The converter of the element takes the page size and the margins from the page; its other settings are
            // set as for a HTML to PDF conversion
            htmlElement.Converter.MediaType = model.MediaType;
            // The headings of the HTML content join the bookmarks of the document
            htmlElement.Converter.Document.GenerateDocumentOutline = model.GenerateDocumentOutline;

            if (model.RetrieveElementPositions)
            {
                // The positions of the elements matching the selector are reported in the render information
                htmlElement.HtmlElementsInfoSelector = model.HtmlElementsSelector;
            }

            PdfHtmlRenderInfo htmlRenderInfo = pdfEditor.AddHtml(currentPage, htmlElement);

            // The elements after the HTML content are placed below it, at the end of the content on its last page
            currentPage = htmlRenderInfo.LastPageNumber;
            crtYPos = (int)htmlRenderInfo.LastPageRectangle.Bounds.Bottom + 15;

            PdfRectangleElement separator = new PdfRectangleElement(leftMargin, crtYPos, contentWidth, 1)
            {
                FillColor = PdfColor.DarkBlue,
                BorderColor = null
            };
            pdfEditor.AddRectangle(currentPage, separator);

            PdfTextElement closingElement = new PdfTextElement(
                string.Format("The HTML content was rendered on {0} page(s), from page {1} to page {2}. This text was added after it.",
                    htmlRenderInfo.PagesCount, htmlRenderInfo.FirstPageNumber, htmlRenderInfo.LastPageNumber), textFont)
            {
                X = leftMargin,
                Y = crtYPos + 8,
                Width = contentWidth
            };
            var closingInfo = pdfEditor.AddText(currentPage, closingElement);
            currentPage = closingInfo.LastPageRectangle.PageNumber;
            crtYPos = (int)closingInfo.LastPageRectangle.Bounds.Bottom + 10;

            if (model.RetrieveElementPositions)
            {
                // The page and the rectangle of each matching element; an element split by a page break has a rectangle for each page
                StringBuilder positions = new StringBuilder();
                foreach (HtmlElementInfo elementInfo in htmlRenderInfo.HtmlElementsInfo.Elements)
                {
                    positions.Append(elementInfo.TagName);
                    if (!string.IsNullOrEmpty(elementInfo.Id))
                        positions.Append(" #").Append(elementInfo.Id);
                    positions.Append(" \"").Append(Shorten(elementInfo.Text)).Append("\":");
                    foreach (PdfRenderedRectangle rectangle in elementInfo.RenderedRectangles)
                    {
                        positions.Append(string.Format(" page {0} ({1:0}, {2:0}, {3:0}, {4:0})", rectangle.PageNumber,
                            rectangle.Bounds.X, rectangle.Bounds.Y, rectangle.Bounds.Width, rectangle.Bounds.Height));
                    }
                    positions.Append('\n');
                }

                PdfTextElement positionsElement = new PdfTextElement(
                    "Positions of the elements matching \"" + model.HtmlElementsSelector + "\":\n" + positions, smallFont)
                {
                    X = leftMargin,
                    Y = crtYPos,
                    Width = contentWidth,
                    ContinueOnNextPage = true,
                    ContinuationTopMargin = topMargin,
                    ContinuationBottomMargin = bottomMargin
                };
                pdfEditor.AddText(currentPage, positionsElement);
            }

            byte[] outPdfBuffer = pdfEditor.Save();
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "HTML_in_Existing_Pdf_Document.pdf";
            return fileResult;
        }

        private static string Shorten(string text)
        {
            text = (text ?? string.Empty).Replace('\n', ' ').Replace('\r', ' ').Trim();
            return text.Length > 40 ? text.Substring(0, 40) + "..." : text;
        }

        private AddHtmlToExistingPdfViewModel SetViewModel()
        {
            var model = new AddHtmlToExistingPdfViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder
            {
                Scheme = request.Scheme,
                Host = request.Host.Host,
                Path = request.PathBase.ToString() + request.Path.ToString(),
                Query = request.QueryString.ToString()
            };
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(
                0, currentPageUrl.Length - "AddHtmlToExistingPdf".Length);
            string contentRootPath = m_hostingEnvironment.ContentRootPath + "/wwwroot/";

            // A one-page document with a letterhead; the content goes between its header and footer
            model.PdfFileUrl = rootUrl + "DemoFiles/Pdf/Letterhead.pdf";
            model.HtmlCode = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoFiles/Html/AutoOutlines.html"));
            model.BaseUrl = rootUrl + "DemoFiles/Html/";
            return model;
        }

        private string GetDemoFilesPath() => m_hostingEnvironment.ContentRootPath + "/wwwroot" + "/DemoFiles/";
        private string GetDemoFontsPath() => Path.Combine(GetDemoFilesPath(), "Fonts");
    }
}
```
