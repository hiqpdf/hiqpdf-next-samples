namespace HiQPdf_Next_AspNetDemo.Models
{
    public class AddBookmarksAndOpenActionViewModel
    {
        public string UrlOrHtmlCode { get; set; } = "ConvertUrl";
        public string Url { get; set; } = "https://www.hiqpdf.com/html/document.html";
        public string HtmlCode { get; set; }
        public string BaseUrl { get; set; } = "";

        public bool GenerateDocumentOutline { get; set; } = true;
        public bool AddBookmarks { get; set; } = true;
        public bool StyleBookmarks { get; set; } = true;
        public bool AddStartPdf { get; set; } = false;
        public bool ShowBookmarksPanel { get; set; } = true;
        public string OpenAction { get; set; } = "None";
    }
}
