# Auto Create Table of Contents

HiQPdf HTML to PDF Converter can be configured to automatically create a table of contents in a PDF document based on H1 to H6 heading tags found in an HTML document by enabling the PdfDocumentControl.GenerateTableOfContents option. An object of type PdfDocumentControl is exposed by the HtmlToPdf.Document property. The code below can be used to enable table of contents generation in the PDF document.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/auto-create-table-of-contents.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Auto Create Table of Contents | 5 |
| `Sample2.cs` | Count the Start Pages and the Page Numbers Font | 3 |
| `Sample3.html` | Custom Table of Contents Entries Using the data-heading Attribute | 44 |
| `Sample4.cs` | Table of Contents Entries from CSS Selectors | 2 |
| `Sample5.cs` | Table Title | 2 |
| `Sample6.cs` | Inline Table of Contents | 2 |
| `Sample7.html` | Inline Table of Contents | 1 |
| `Sample8.cs` | Table of Contents Mode | 3 |
| `Sample9.cs` | Table of Contents Style | 147 |
| `Sample10.cs` | Demo Source Code | 264 |

## Sample1.cs - Auto Create Table of Contents

```csharp
// create the HTML to PDF converter
HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

// set if a table of contents is automatically created in the PDF document from HTML heading tags
htmlToPdfConverter.Document.GenerateTableOfContents = true;
```

## Sample2.cs - Count the Start Pages and the Page Numbers Font

```csharp
htmlToPdfConverter.Document.TableOfContents.CountTocPages = true;
htmlToPdfConverter.Document.TableOfContents.CountStartPages = false;
htmlToPdfConverter.Document.TableOfContents.PageNumbersFont = PdfFontManager.CreateBaseFont(fontFilePath);
```

## Sample3.html - Custom Table of Contents Entries Using the data-heading Attribute

```html
<!DOCTYPE html>
<html>
<head>
    <title>Auto Create Table of Contents</title>
    <link href="styles/webfonts.css" type="text/css" rel="stylesheet">
</head>
<body style="font-family: Verdana, sans-serif; font-size: 16px">
    <br />
    <br />
    <h1>Contents</h1>
    <a href="#Chapter1">Go To Chapter 1</a>
    <br />
    <a href="#Chapter2">Go To Chapter 2</a>
    <br />
    <a href="#Chapter3">Go To Chapter 3</a>
    <br />
    <a href="#CustomTocItems">Go To Custom TOC Items</a>
    <br />
    <!-- This DIV is the container for inline table of contents.
    If it is not explicitly defined, a default one is created
    before the HTML content of the converted page -->
    <div id="html-to-pdf-toc"></div>
    <h2 style="page-break-before: always" id="Chapter1">Chapter 1</h2>
    This is the chapter 1 content.
    <h2 style="page-break-before: always" id="Chapter2">Chapter 2</h2>
    This is the chapter 2 content.
    <h2 style="page-break-before: always" id="Chapter3">Chapter 3</h2>
    This is the chapter 3 content.

    <!-- Custom table of contents items created with the data-heading attribute.
     Any element (not only H1-H6) becomes a table of contents entry when it has
     a data-heading attribute with a valid level (1 to 6). -->
    <h2 style="page-break-before: always" id="CustomTocItems">Custom Table of Contents Example</h2>
    These table of contents entries are created from ordinary elements using the data-heading attribute.
    <div data-heading="3">Custom TOC Item - Level 3</div>
    This entry was added to the table of contents using a custom &lt;div&gt; element with data-heading="3".
    <div data-heading="3" data-heading-text="Custom TOC Item With Explicit Title">This visible text is ignored for the table of contents</div>
    This entry uses data-heading-text to set the table of contents title independently of the element text.
    <h3 data-heading="false">Excluded Heading (data-heading="false")</h3>
    This is a real H3 heading, but it is excluded from the table of contents because of data-heading="false".

    <p><i>Note: The custom data-heading attribute is enabled only when the custom table of contents mode is used.</i></p>
</body>
</html>
```

## Sample4.cs - Table of Contents Entries from CSS Selectors

```csharp
htmlToPdfConverter.Document.GenerateTableOfContents = true;
htmlToPdfConverter.Document.TableOfContents.HeadingSelectors = new string[] { "h1", ".section-title" };
```

## Sample5.cs - Table Title

```csharp
// set the table of contents title
htmlToPdfConverter.Document.TableOfContents.Title = "Table of Contents";
```

## Sample6.cs - Inline Table of Contents

```csharp
// set if the table of contents is rendered inline inside a DIV element with 'html-to-pdf-toc' ID
htmlToPdfConverter.Document.TableOfContents.Inline = true;
```

## Sample7.html - Inline Table of Contents

```html
<div id="html-to-pdf-toc"></div>
```

## Sample8.cs - Table of Contents Mode

```csharp
// set if the browser capabilities are used when creating the table of contents
// this option does not have effect if the table of contents is inline
htmlToPdfConverter.Document.TableOfContents.UseBrowserMode = true;
```

## Sample9.cs - Table of Contents Style

```csharp
            htmlToPdfConverter.Document.TableOfContents.Style = """
#html-to-pdf-toc {
    font-family: Arial, sans-serif;
    margin: 0px;
    padding: 10px;
    box-sizing: border-box;
    background-color: #FFFFFF;
    width: 100%;
    position: relative;
    display : block;
    z-index: 100;
    opacity: 1;

    /* uncomment the lines below to force PDF page breaks before and after inline TOC */
    /*page-break-after : always;
    page-break-before : always;*/

    /* uncomment the line below for RTL table of contents*/
    /*direction : rtl;*/
}

/* TOC title style */
#html-to-pdf-toc .toc-title {
    font-size: 22px;
    font-weight: bold;
    margin-bottom: 15px;
    color: #444444;
    text-align: center;
}

/* Common style for all TOC entries text */
#html-to-pdf-toc li .toc-link {
    order: 1;
    text-decoration: none;
    color: inherit;
    padding: 0px;
    margin: 0px;
}

/* Level specific style for TOC entries text */

#html-to-pdf-toc li .toc-link-level-1 {
    font-weight: bold;
    font-size: 18px;
    color: #111111;
}

#html-to-pdf-toc li .toc-link-level-2 {
    font-weight: bold;
    font-size: 16px;
    color: #222222;
}

#html-to-pdf-toc li .toc-link-level-3 {
    font-weight: bold;
    font-size: 14px;
    color: #333333;
}

#html-to-pdf-toc li .toc-link-level-4 {
    font-weight: normal;
    font-size: 12px;
    color: #333333;
}

#html-to-pdf-toc li .toc-link-level-5 {
    font-weight: normal;
    font-size: 11px;
    color: #333333;
    font-style: italic;
}

#html-to-pdf-toc li .toc-link-level-6 {
    font-weight: normal;
    font-size: 10px;
    color: #333333;
    font-style: italic;
}

/* Common style for all page numbers */
#html-to-pdf-toc li .page-link {
    order: 3;
    font-family: Arial, sans-serif;
    font-size: 16px;
    font-weight: bold;
    font-style: normal;
    text-decoration: none;
    padding: 0px;
    margin: 0px;
    color: #111111;
}

/* Style for space between entry text and page number */
#html-to-pdf-toc li::after {
    flex-grow: 1;
    order: 2;
    content: "";
    height: 1em;
    /* comment the line below to remove the dotted line from TOC */
    border-bottom: 2px dotted lightgray;
}

#html-to-pdf-toc ul {
    list-style-type: none;
    padding: 0px;
}

/* Common style for all TOC entries*/
#html-to-pdf-toc li {
    font-size: 14px;
    display: flex;
    padding: 0px;
    margin: 0px;
}

/* Level specific style for TOC entries */

#html-to-pdf-toc ul li.level-1 {
    margin-bottom: 10px;
    margin-inline-start: 0px;
}

#html-to-pdf-toc ul li.level-2 {
    margin-bottom: 8px;
    margin-inline-start: 20px;
}

#html-to-pdf-toc ul li.level-3 {
    margin-bottom: 6px;
    margin-inline-start: 40px;
}

#html-to-pdf-toc ul li.level-4 {
    margin-bottom: 4px;
    margin-inline-start: 60px;
}

#html-to-pdf-toc ul li.level-5 {
    margin-bottom: 2px;
    margin-inline-start: 80px;
}

#html-to-pdf-toc ul li.level-6 {
    margin-bottom: 2px;
    margin-inline-start: 100px;
}
""";
```

## Sample10.cs - Demo Source Code

```csharp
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
```
