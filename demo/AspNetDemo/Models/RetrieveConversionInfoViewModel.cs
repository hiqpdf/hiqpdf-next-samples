namespace HiQPdf_Next_AspNetDemo.Models
{
    public class RetrieveConversionInfoViewModel
    {
        public string UrlOrHtmlCode { get; set; } = "ConvertUrl";
        public string Url { get; set; } = "https://www.hiqpdf.com/html/document.html";
        public string HtmlCode { get; set; }
        public string BaseUrl { get; set; } = "";

        public bool GenerateTableOfContents { get; set; } = true;
        public bool AddStartPdf { get; set; } = true;
        public bool AddEndPdf { get; set; } = true;
        public string InfoPagePosition { get; set; } = "End";
    }
}
