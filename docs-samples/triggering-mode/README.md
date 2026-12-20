# Set Conversion Triggering Mode

The converter offers two conversion triggering modes: Auto and Manual. The triggering mode is controlled by the HtmlToPdf.TriggerMode property of the converter.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/triggering-mode.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Script Executed after Load | 4 |
| `Sample2.html` | HTML Script to Manually Trigger Conversion | 59 |
| `Sample3.cs` | Demo Source Code | 88 |

## Sample1.cs - Script Executed after Load

```csharp
htmlToPdfConverter.AfterLoadJavaScript =
    "await new Promise(resolve => setTimeout(resolve, 2000));" +
    "document.body.insertAdjacentHTML('beforeend', '<p>Added by the script executed after load</p>');";
htmlToPdfConverter.WaitAfterLoadJavaScript = true;
```

## Sample2.html - HTML Script to Manually Trigger Conversion

```html
<html>
<head>
    <title>Conversion Triggering Mode</title>
    <link href="styles/webfonts.css" type="text/css" rel="stylesheet">
</head>
<body>
    <br />
    <br />
    <span style="font-family: Verdana, sans-serif; font-size: 10pt">
        When the triggering mode is 'Manual' the conversion is triggered by the call to <b>hiqPdfConverter_startConversion()</b>
        from JavaScript.<br />
        In this example document the hiqPdfConverter_startConversion() method is called when the ticks count
        reached 100 which happens in about 3 seconds.
    </span>
    <br />
    <br />
    <b>Ticks Count:</b> <span style="color: Red" id="ticks">0</span>
    <br />
    <br />
    <!-- display HiQPdf HTML converter version if the document is loaded in converter-->
    <span style="font-family: Verdana, sans-serif; font-size: 10pt">
        HiQPdf Info:
        <script type="text/javascript">
            // check if the document is loaded in HiQPdf HTML to PDF Converter
            if (typeof hiqPdfInfo == "undefined") {
                // hiqPdfInfo object is not defined and the document is loaded in a browser
                document.write("Not in HiQPdf");
            }
            else {
                // hiqPdfInfo object is defined and the document is loaded in converter
                document.write(hiqPdfInfo.Version);
            }
        </script>
    </span>
    <br />
    <script type="text/javascript">
        var ticks = 0;
        function tick() {
            // increment ticks count
            ticks++;

            var ticksElement = document.getElementById("ticks");
            // set ticks count
            ticksElement.innerHTML = ticks;
            if (typeof hiqPdfConverter_startConversion == 'function' && ticks == 100) {
                // trigger conversion
                ticksElement.style.color = "green";
                hiqPdfConverter_startConversion();
            }
            else {
                // wait one more tick
                setTimeout("tick()", 30);
            }
        }

        tick();
    </script>
</body>
</html>
```

## Sample3.cs - Demo Source Code

```csharp
using System.IO;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class ConversionTriggeringModeController : Controller
    {
        IWebHostEnvironment m_hostingEnvironment;

        public ConversionTriggeringModeController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        // GET: ConversionTriggeringMode
        public ActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertToPdf(ConversionTriggeringModeViewModel model)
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

            // set triggering mode; for WaitTime mode set the wait time before convert
            switch (model.TriggeringMode)
            {
                case "Auto":
                    htmlToPdfConverter.TriggerMode = ConversionTriggerMode.Auto;
                    htmlToPdfConverter.WaitBeforeConvert = model.WaitTime;
                    break;
                case "Manual":
                    htmlToPdfConverter.TriggerMode = ConversionTriggerMode.Manual;
                    break;
                default:
                    htmlToPdfConverter.TriggerMode = ConversionTriggerMode.Auto;
                    break;
            }

            if (model.ExecuteScriptAfterLoad && !string.IsNullOrWhiteSpace(model.AfterLoadScript))
            {
                // A script executed in the page after it was loaded, before the conversion starts; it can fill fields,
                // click buttons or add content. The conversion waits for the script to finish when the flag is set, so
                // the script can await asynchronous operations; otherwise the conversion continues while the script runs
                htmlToPdfConverter.AfterLoadJavaScript = model.WaitAfterLoadScript
                    ? model.AfterLoadScript
                    : "(async () => { " + model.AfterLoadScript + " })();";
                htmlToPdfConverter.WaitAfterLoadJavaScript = model.WaitAfterLoadScript;
            }

            // convert the HTML to PDF
            byte[] pdfBuffer = htmlToPdfConverter.ConvertHtmlToMemory(model.HtmlCode, null);

            FileResult fileResult = new FileContentResult(pdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "TriggeringMode.pdf";

            return fileResult;
        }

        private ConversionTriggeringModeViewModel SetViewModel()
        {
            var model = new ConversionTriggeringModeViewModel();

            var contentRootPath = Path.Combine(m_hostingEnvironment.ContentRootPath, "wwwroot");
            model.HtmlCode = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoFiles/Html/TriggeringMode.html"));

            return model;
        }
    }
}
```
