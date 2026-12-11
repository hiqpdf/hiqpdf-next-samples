using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class AddAttachmentsToGeneratedPdfViewModel
    {
        public string UrlOrHtmlCode { get; set; } = "ConvertUrl";
        public string Url { get; set; } = "https://www.hiqpdf.com/html/document.html";
        public string HtmlCode { get; set; } = "";
        public string BaseUrl { get; set; } = "";
        public PdfStandard PdfStandard { get; set; } = PdfStandard.None;
    }
}