using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class CreatePdfDocumentsWithHtmlViewModel
    {
        public string UrlOrHtmlCode { get; set; } = "ConvertUrl";
        public string Url { get; set; } = "https://www.hiqpdf.com/html/document.html";
        public string HtmlCode { get; set; }
        public string BaseUrl { get; set; } = "";

        public float ElementX { get; set; } = 0;
        public float ElementWidth { get; set; } = 0;
        public string MediaType { get; set; } = "screen";
        public bool GenerateDocumentOutline { get; set; } = true;
        public bool RetrieveElementPositions { get; set; } = true;
        public string HtmlElementsSelector { get; set; } = "h1, h2";
        public bool AddSecondElement { get; set; } = true;
        public bool AddPageNumbers { get; set; } = true;
        public bool FollowingElementsOnNewPage { get; set; } = false;

        public PdfStandard PdfStandard { get; set; } = PdfStandard.None;

        public float ElementY { get; set; } = 0;
    }
}
