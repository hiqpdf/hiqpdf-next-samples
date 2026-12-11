using System.IO;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class PdfHeadersAndFootersBrowserModeController : Controller
    {
        IWebHostEnvironment m_hostingEnvironment;
        public PdfHeadersAndFootersBrowserModeController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        // GET: PdfHeadersAndFooters
        public ActionResult Index()
        {
            var model = SetViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertToPdf(PdfHeadersAndFootersBrowserModeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            // create the HTML to PDF converter
            HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

            // enable the header and footer display in the generated PDF document
            htmlToPdfConverter.Document.DisplayHeaderFooter = model.DisplayHeaderFooter;

            if (htmlToPdfConverter.Document.DisplayHeaderFooter)
            {
                if (model.HeaderEnabled)
                {
                    // create space for header content
                    if (model.HeaderHeight.HasValue)
                        htmlToPdfConverter.Document.Margins.Top = model.HeaderHeight.Value;

                    // set header template
                    string headerTemplateHtml = model.HeaderHtml;
                    htmlToPdfConverter.Document.HeaderTemplate = headerTemplateHtml;
                }

                if (model.FooterEnabled)
                {
                    // create space for the footer content
                    if (model.FooterHeight.HasValue)
                        htmlToPdfConverter.Document.Margins.Bottom = model.FooterHeight.Value;

                    string footerTemplateHtml = model.FooterHtml;
                    htmlToPdfConverter.Document.FooterTemplate = footerTemplateHtml;
                }
            }

            byte[] pdfBuffer = htmlToPdfConverter.ConvertUrlToMemory(model.Url);

            FileResult fileResult = new FileContentResult(pdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "PdfHeadersAndFooters.pdf";

            return fileResult;
        }

        private PdfHeadersAndFootersBrowserModeViewModel SetViewModel()
        {
            var model = new PdfHeadersAndFootersBrowserModeViewModel();

            var contentRootPath = Path.Combine(m_hostingEnvironment.ContentRootPath, "wwwroot");
            model.HeaderHtml = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoFiles/Html/HeaderTemplate.html"));
            model.FooterHtml = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoFiles/Html/FooterTemplate.html"));

            return model;
        }
    }
}
