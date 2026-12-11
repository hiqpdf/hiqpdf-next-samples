namespace HiQPdf_Next_AspNetDemo.Models
{
    public class AutoOutlinesAndLinksViewModel
    {
        public string UrlOrHtmlCode { get; set; } = "ConvertUrl";
        public string Url { get; set; } = "https://www.hiqpdf.com/html/document.html";
        public string HtmlCode { get; set; } = "";
        public string BaseUrl { get; set; } = "";
        public bool GenerateOutlines { get; set; } = true;
        public bool UseBrowserOutlineMode { get; set; } = false;
        public string OutlineSelectors { get; set; } = "";
    }
}