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
