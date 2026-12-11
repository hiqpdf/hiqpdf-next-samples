using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

using HiQPdf;

namespace HiQPdf_Demo.Controllers
{
    public class CreateElectronicInvoiceController : Controller
    {
        IWebHostEnvironment m_hostingEnvironment;
        public CreateElectronicInvoiceController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        // GET: CreateElectronicInvoice
        public ActionResult Index()
        {
            SetCrtPageUri();

            ViewData["HtmlCode"] = System.IO.File.ReadAllText(m_hostingEnvironment.ContentRootPath + "/wwwroot" + "/DemoFiles/Html/Electronic_Invoice.html");

            return View();
        }

        [HttpPost]
        public ActionResult ConvertToPdf(IFormCollection collection)
        {
            // create the HTML to PDF converter
            HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

            // set a demo serial number
            htmlToPdfConverter.SerialNumber = "YCgJMTAE-BiwJAhIB-EhlWTlBA-UEBRQFBA-U1FOUVJO-WVlZWQ==";

            // read the invoice XML, the uploaded file or the selected sample; the profile and the document type
            // (invoice, credit note, order) are taken from the XML itself
            HiQPdf.Next.ElectronicInvoice invoice = HiQPdf.Next.ElectronicInvoice.FromXml(ReadInvoiceXml(collection));

            // how the embedded XML relates to the visible page
            invoice.Relationship = GetSelectedRelationship(collection["dropDownListRelationship"]);

            // the classic converter runs over a HiQPdf.Next converter, created for each conversion and exposed by
            // the Next property; the NextConverterCreated event sets on it the options that have no classic
            // counterpart: the PDF/A-3 standard an electronic invoice needs, the embedded invoice with the
            // metadata invoice software looks for and the Attachments panel opened on document load
            htmlToPdfConverter.NextConverterCreated += nextConverter =>
            {
                nextConverter.Document.PdfStandard = GetSelectedPdfStandard(collection["dropDownListPdfStandard"]);
                nextConverter.Document.AddElectronicInvoice(invoice);
                nextConverter.Document.Viewer.PageMode = HiQPdf.Next.PdfPageMode.Attachments;
            };

            // convert the invoice HTML code to a PDF memory buffer
            byte[] pdfBuffer = htmlToPdfConverter.ConvertHtmlToMemory(collection["textBoxHtmlCode"], collection["textBoxBaseUrl"]);

            FileResult fileResult = new FileContentResult(pdfBuffer, "application/pdf");
            fileResult.FileDownloadName = string.Format("{0}_{1}_{2}.pdf", invoice.DocumentType, invoice.InvoiceNumber, invoice.Profile);

            return fileResult;
        }

        private byte[] ReadInvoiceXml(IFormCollection collection)
        {
            IFormFile uploadedFile = collection.Files["invoiceXmlFileInput"];
            if (uploadedFile != null && uploadedFile.Length > 0)
            {
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    uploadedFile.CopyTo(memoryStream);
                    return memoryStream.ToArray();
                }
            }

            // only file names from the samples folder are accepted
            string fileName = Path.GetFileName(collection["dropDownListSampleInvoice"].ToString());
            string filePath = m_hostingEnvironment.ContentRootPath + "/wwwroot" + "/DemoFiles/Invoices/" + fileName;
            if (fileName.Length == 0 || !System.IO.File.Exists(filePath))
                throw new Exception("No invoice XML provided: upload a file or select a sample");

            return System.IO.File.ReadAllBytes(filePath);
        }

        private HiQPdf.Next.PdfAttachmentRelationship GetSelectedRelationship(string selectedValue)
        {
            HiQPdf.Next.PdfAttachmentRelationship relationship;
            return Enum.TryParse(selectedValue, out relationship) ? relationship : HiQPdf.Next.PdfAttachmentRelationship.Alternative;
        }

        private HiQPdf.Next.PdfStandard GetSelectedPdfStandard(string selectedValue)
        {
            HiQPdf.Next.PdfStandard pdfStandard;
            return Enum.TryParse(selectedValue, out pdfStandard) ? pdfStandard : HiQPdf.Next.PdfStandard.PdfA3b;
        }

        private void SetCrtPageUri()
        {
            HttpRequest httpRequest = this.ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = httpRequest.Scheme;
            uriBuilder.Host = httpRequest.Host.Host;
            if (httpRequest.Host.Port != null)
                uriBuilder.Port = (int)httpRequest.Host.Port;
            uriBuilder.Path = httpRequest.PathBase.ToString() + httpRequest.Path.ToString();
            uriBuilder.Query = httpRequest.QueryString.ToString();

            ViewData["CrtPageUri"] = uriBuilder.Uri.AbsoluteUri;
        }
    }
}
