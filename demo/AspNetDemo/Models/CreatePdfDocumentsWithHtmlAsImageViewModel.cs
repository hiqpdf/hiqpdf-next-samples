using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class CreatePdfDocumentsWithHtmlAsImageViewModel
    {
        public string UrlOrHtmlCode { get; set; } = "ConvertHtmlCode";
        public string Url { get; set; } = "https://www.hiqpdf.com/html/document.html";
        public string HtmlCode { get; set; }
        public string BaseUrl { get; set; } = "";

        public float ElementX { get; set; } = 0;
        public float ElementY { get; set; } = 0;
        public float ElementWidth { get; set; } = 0;
        public float ElementHeight { get; set; } = 0;
        public int BrowserWidth { get; set; } = 1024;
        public int Resolution { get; set; } = 150;
        public bool ContinueOnNextPage { get; set; } = true;

        public PdfStandard PdfStandard { get; set; } = PdfStandard.None;
    }
}
