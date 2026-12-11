using Microsoft.AspNetCore.Http;
using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class CreateElectronicInvoicePdfViewModel
    {
        public string HtmlCode { get; set; }
        public string BaseUrl { get; set; } = string.Empty;

        // Name of one of the sample invoice XML files, used when no file is uploaded
        public string SampleInvoice { get; set; } = "Invoice_EN_16931.xml";

        // Invoice XML uploaded by the user; takes priority over the sample
        public IFormFile InvoiceXmlFile { get; set; }

        public PdfAttachmentRelationship Relationship { get; set; } = PdfAttachmentRelationship.Alternative;

        // Only the PDF/A-3 standards can carry an electronic invoice
        public PdfStandard PdfStandard { get; set; } = PdfStandard.PdfUa1PdfA3a;
    }
}
