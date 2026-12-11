using Microsoft.AspNetCore.Http;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class AddHtmlToExistingPdfViewModel
    {
        public string PdfFileUrl { get; set; }
        public IFormFile PdfFile { get; set; }

        public string UserPassword { get; set; } = string.Empty;
        public string OwnerPassword { get; set; } = string.Empty;

        public string UrlOrHtmlCode { get; set; } = "ConvertUrl";
        public string Url { get; set; } = "https://www.hiqpdf.com/html/document.html";
        public string HtmlCode { get; set; }
        public string BaseUrl { get; set; } = "";

        public float ElementX { get; set; } = 0;
        public float ElementY { get; set; } = 0;
        public float ElementWidth { get; set; } = 523;
        public string MediaType { get; set; } = "screen";
        public bool GenerateDocumentOutline { get; set; } = true;
        public bool RetrieveElementPositions { get; set; } = true;
        public string HtmlElementsSelector { get; set; } = "h1, h2";
        public bool InsertContinuationPages { get; set; } = true;
    }
}
