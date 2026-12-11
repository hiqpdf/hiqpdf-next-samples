using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class PdfSecuritySettingsController : Controller
    {
        // GET: PdfSecuritySettings
        public ActionResult Index()
        {
            var model = SetViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertToPdf(PdfSecuritySettingsViewModel model)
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

            // set encryption mode
            htmlToPdfConverter.Document.Security.EncryptionMode = GetSelectedEncryptionMode(model.EncryptionMode);
            // set encryption level
            htmlToPdfConverter.Document.Security.EncryptionLevel = GetSelectedEncryptionLevel(model.EncryptionLevel);

            // set open password
            htmlToPdfConverter.Document.Security.OpenPassword = model.OpenPassword;
            // set permissions password
            htmlToPdfConverter.Document.Security.PermissionsPassword = model.PermissionsPassword;

            // set PDF document permissions
            htmlToPdfConverter.Document.Security.AllowPrinting = model.AllowPrint;
            htmlToPdfConverter.Document.Security.AllowCopyContent = model.AllowCopy;
            htmlToPdfConverter.Document.Security.AllowEditContent = model.AllowEdit;
            htmlToPdfConverter.Document.Security.AllowEditAnnotations = model.AllowEditAnnotations;
            htmlToPdfConverter.Document.Security.AllowFormFilling = model.AllowFillForms;
            // Printing at high resolution can be denied while printing at low resolution stays allowed
            htmlToPdfConverter.Document.Security.AllowHighResolutionPrinting = model.AllowHighResolutionPrinting;
            // Inserting, rotating and deleting pages and creating bookmarks
            htmlToPdfConverter.Document.Security.AllowAssembling = model.AllowAssembling;

            // convert URL to a PDF memory buffer
            string url = model.Url;

            byte[] pdfBuffer = htmlToPdfConverter.ConvertUrlToMemory(url);

            FileResult fileResult = new FileContentResult(pdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "PdfSecuritySettings.pdf";

            return fileResult;
        }

        private PdfEncryptionMode GetSelectedEncryptionMode(string encryptionMode)
        {
            switch (encryptionMode)
            {
                case "RC4":
                    return PdfEncryptionMode.RC4;
                case "AES":
                    return PdfEncryptionMode.AES;
                default:
                    return PdfEncryptionMode.RC4;
            }
        }

        private PdfEncryptionLevel GetSelectedEncryptionLevel(string encryptionLevel)
        {
            switch (encryptionLevel)
            {
                case "Low":
                    return PdfEncryptionLevel.Low;
                case "High":
                    return PdfEncryptionLevel.High;
                case "Very High":
                    return PdfEncryptionLevel.VeryHigh;
                default:
                    return PdfEncryptionLevel.High;
            }
        }

        private PdfSecuritySettingsViewModel SetViewModel()
        {
            var model = new PdfSecuritySettingsViewModel();
            return model;
        }
    }
}
