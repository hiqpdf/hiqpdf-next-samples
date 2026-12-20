# Convert HTML to Markdown

HiQPdf Next for .NET can convert HTML pages and HTML strings to Markdown text. The headings, paragraphs, lists, tables, code blocks, links and images of the HTML document are written with the Markdown syntax, which makes the content easy to store, to index and to pass to AI tools.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/convert-html-to-markdown.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Convert HTML to Markdown Using the HtmlToMarkdown Class | 5 |
| `Sample2.cs` | Convert HTML to Markdown Using the HtmlToMarkdown Class | 6 |
| `Sample3.cs` | Convert HTML to Markdown Using the HtmlToMarkdown Class | 4 |
| `Sample4.cs` | Markdown Options | 5 |
| `Sample5.cs` | Markdown Options | 5 |
| `Sample6.cs` | HTML Loading Options | 2 |
| `Sample7.cs` | Asynchronous HTML to Markdown Methods | 3 |
| `Sample8.cs` | Code Sample - Convert HTML to Markdown | 90 |

## Sample1.cs - Convert HTML to Markdown Using the HtmlToMarkdown Class

```csharp
// Create a HTML to Markdown converter object with default settings
HtmlToMarkdown htmlToMarkdownConverter = new HtmlToMarkdown();

// Convert the web page to a Markdown string
string markdown = htmlToMarkdownConverter.ConvertUrlToMarkdown("https://www.example.com");
```

## Sample2.cs - Convert HTML to Markdown Using the HtmlToMarkdown Class

```csharp
// Create a HTML to Markdown converter object with default settings
HtmlToMarkdown htmlToMarkdownConverter = new HtmlToMarkdown();

// Convert the HTML string to a Markdown string
// The base URL is used to resolve the relative URLs found in the HTML string
string markdown = htmlToMarkdownConverter.ConvertHtmlToMarkdown("<h1>Title</h1><p>The first paragraph</p>", "https://www.example.com/");
```

## Sample3.cs - Convert HTML to Markdown Using the HtmlToMarkdown Class

```csharp
HtmlToMarkdown htmlToMarkdownConverter = new HtmlToMarkdown();

// Convert the web page and write the Markdown text to a file
htmlToMarkdownConverter.ConvertUrlToFile("https://www.example.com", "page.md");
```

## Sample4.cs - Markdown Options

```csharp
// Write the text of the links without their addresses
htmlToMarkdownConverter.IncludeLinks = false;

// Embed the images in the Markdown text
htmlToMarkdownConverter.ImageMode = MarkdownImageMode.Embed;
```

## Sample5.cs - Markdown Options

```csharp
// Convert only the main content of the page
htmlToMarkdownConverter.ConvertedElementsSelector = "main";

// Leave the navigation and the footer out of the Markdown
htmlToMarkdownConverter.ExcludedElementsSelector = "nav, footer";
```

## Sample6.cs - HTML Loading Options

```csharp
// Start the conversion after the element with the given CSS selector is present in the page
htmlToMarkdownConverter.WaitForSelector = "#content-loaded";
```

## Sample7.cs - Asynchronous HTML to Markdown Methods

```csharp
HtmlToMarkdown htmlToMarkdownConverter = new HtmlToMarkdown();

string markdown = await htmlToMarkdownConverter.ConvertUrlToMarkdownAsync("https://www.example.com", cancellationToken);
```

## Sample8.cs - Code Sample - Convert HTML to Markdown

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class HtmlToMarkdownController : Controller
    {
        public IActionResult Index()
        {
            var model = new HtmlToMarkdownViewModel();

            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertToMarkdown(HtmlToMarkdownViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            // create the HTML to Markdown converter
            HtmlToMarkdown htmlToMarkdownConverter = new HtmlToMarkdown();

            // set browser width
            htmlToMarkdownConverter.BrowserWidth = model.BrowserWidth;

            // write the links of the HTML document as Markdown links
            htmlToMarkdownConverter.IncludeLinks = model.IncludeLinks;

            // set how the images of the HTML document are written in Markdown
            htmlToMarkdownConverter.ImageMode = SelectedImageMode(model.ImageMode);

            // set wait time before starting conversion
            htmlToMarkdownConverter.WaitBeforeConvert = model.WaitTime;

            // set HTML Load timeout
            htmlToMarkdownConverter.HtmlLoadedTimeout = model.LoadHtmlTimeout;

            string markdown = null;
            if (model.UrlOrHtmlCode == "ConvertUrl")
            {
                // convert URL
                string url = model.Url;

                markdown = htmlToMarkdownConverter.ConvertUrlToMarkdown(url);
            }
            else
            {
                // convert HTML code
                string htmlCode = model.HtmlCode;
                string baseUrl = model.BaseUrl;

                markdown = htmlToMarkdownConverter.ConvertHtmlToMarkdown(htmlCode ?? string.Empty, baseUrl);
            }

            // send the Markdown file to browser
            FileResult fileResult = new FileContentResult(Encoding.UTF8.GetBytes(markdown), "text/markdown; charset=utf-8");
            fileResult.FileDownloadName = "HtmlToMarkdown.md";

            return fileResult;
        }

        private MarkdownImageMode SelectedImageMode(string selectedValue)
        {
            switch (selectedValue)
            {
                case "None":
                    return MarkdownImageMode.None;
                case "KeepSource":
                    return MarkdownImageMode.KeepSource;
                case "Embed":
                    return MarkdownImageMode.Embed;
                default:
                    return MarkdownImageMode.Link;
            }
        }
    }
}
```
