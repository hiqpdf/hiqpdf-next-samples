# Set HTTP Request Headers

The HiQPdf HTML to PDF and HTML to Image converters can be configured to transmit a set of custom HTTP headers to the web server when requesting the web page to be converted. For example, the HTTP headers to be transmitted to the web server are added to the HttpHeaders collection of the HiQPdf.Next.HtmlToPdf object using the KeyValueCollection.Add(String, String) method, which takes the HTTP header name and HTTP header value as parameters.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/custom-http-headers.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Set HTTP Request Headers | 62 |

## Sample1.cs - Set HTTP Request Headers

```csharp
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class HttpHeadersController : Controller
    {
        public IActionResult Index()
        {
            var model = new HttpHeadersViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertToPdf(HttpHeadersViewModel model)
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

            // Set the repeat HTTP headers option to control the inclusion of headers
            // for each requested resource in the HTML document
            htmlToPdfConverter.RepeatHttpHeaders = model.RepeatHttpHeaders;

            // Set HTTP request headers
            // The caller must provide a valid HTTP header name and printable ASCII value

            if (!string.IsNullOrEmpty(model.Header1Name) && !string.IsNullOrEmpty(model.Header1Value))
                htmlToPdfConverter.HttpHeaders.Add(model.Header1Name, model.Header1Value);

            if (!string.IsNullOrEmpty(model.Header2Name) && !string.IsNullOrEmpty(model.Header2Value))
                htmlToPdfConverter.HttpHeaders.Add(model.Header2Name, model.Header2Value);

            if (!string.IsNullOrEmpty(model.Header3Name) && !string.IsNullOrEmpty(model.Header3Value))
                htmlToPdfConverter.HttpHeaders.Add(model.Header3Name, model.Header3Value);

            if (!string.IsNullOrEmpty(model.Header4Name) && !string.IsNullOrEmpty(model.Header4Value))
                htmlToPdfConverter.HttpHeaders.Add(model.Header4Name, model.Header4Value);

            if (!string.IsNullOrEmpty(model.Header5Name) && !string.IsNullOrEmpty(model.Header5Value))
                htmlToPdfConverter.HttpHeaders.Add(model.Header5Name, model.Header5Value);

            byte[] pdfBuffer = htmlToPdfConverter.ConvertUrlToMemory(model.Url);

            FileResult fileResult = new FileContentResult(pdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "HTTP_Request_Headers.pdf";

            return fileResult;
        }
    }
}
```
