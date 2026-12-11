using System.IO;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class MediaTypeSelectionController : Controller
    {
        IWebHostEnvironment m_hostingEnvironment;

        public MediaTypeSelectionController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        // GET: MediaTypeSelection
        public ActionResult Index()
        {
            var model = SetViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertToPdf(MediaTypeSelectionViewModel model)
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

            // set the selected media type
            htmlToPdfConverter.MediaType = model.MediaType;

            // convert HTML to PDF
            byte[] pdfBuffer = htmlToPdfConverter.ConvertHtmlToMemory(model.HtmlCode, null);

            FileResult fileResult = new FileContentResult(pdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "MediaTypes.pdf";

            return fileResult;
        }

        private MediaTypeSelectionViewModel SetViewModel()
        {
            var model = new MediaTypeSelectionViewModel();

            try
            {
                var htmlFile = Path.Combine(m_hostingEnvironment.ContentRootPath, "wwwroot", "DemoFiles", "Html", "MediaTypeSelection.html");
                if (System.IO.File.Exists(htmlFile))
                    model.HtmlCode = System.IO.File.ReadAllText(htmlFile);
            }
            catch
            {
                model.HtmlCode = "";
            }

            return model;
        }
    }
}