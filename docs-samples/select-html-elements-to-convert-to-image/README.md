# Select HTML Elements to Convert to Image

You can convert only selected parts of an HTML page to an image by specifying a CSS selector. This allows you to choose exactly which content is included in the image and to either remove or simply hide the unselected elements.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/select-html-elements-to-convert-to-image.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Code Sample - Select HTML Elements to Convert to Image | 107 |

## Sample1.cs - Code Sample - Select HTML Elements to Convert to Image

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
    public class SelectHtmlElementsToConvertToImageController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public SelectHtmlElementsToConvertToImageController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public ActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertHtmlToImage(SelectHtmlElementsToConvertToImageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            // Create a HTML to Image converter object with default settings
            HtmlToImage htmlToImageConverter = new HtmlToImage();

            bool enableElementsSelector = model.EnableElementsSelector;
            if (enableElementsSelector)
            {
                // The CSS selector used to identify the elements to include in the image
                htmlToImageConverter.ConvertedElementsSelector = model.ConvertedElementsSelector;

                // Specify whether elements that are not matched by ConvertedElementsSelector
                // should be completely removed from the layout rather than just hidden
                htmlToImageConverter.RemoveUnselectedElements = model.RemoveUnselectedElements;

                // Allow image to auto-resize at minimum height
                htmlToImageConverter.BrowserHeight = 1;
            }

            byte[] outImageBuffer = null;

            if (model.HtmlPageSource == "Html")
            {
                string htmlWithForm = model.HtmlString;
                string baseUrl = model.BaseUrl;

                // Convert a HTML string to a PNG image
                outImageBuffer = htmlToImageConverter.ConvertHtmlToMemory(htmlWithForm, baseUrl, ImageType.Png);
            }
            else
            {
                string url = model.Url;

                // Convert the HTML page to a PNG image
                outImageBuffer = htmlToImageConverter.ConvertUrlToMemory(url, ImageType.Png);
            }

            // Send the image file to browser
            FileResult fileResult = new FileContentResult(outImageBuffer, "image/png");
            fileResult.FileDownloadName = "SelectHtmlElementsToConvertToImage.png";

            return fileResult;
        }

        private SelectHtmlElementsToConvertToImageViewModel SetViewModel()
        {
            var model = new SelectHtmlElementsToConvertToImageViewModel();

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
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "SelectHtmlElementsToConvertToImage".Length);

            model.HtmlString = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoFiles/Html/Partially_Converted.html"));
            model.BaseUrl = rootUrl + "DemoFiles/Html/";
            model.Url = rootUrl + "DemoFiles/Html/Partially_Converted.html";

            return model;
        }
    }
}
```
