namespace HiQPdf_Next_AspNetDemo.Models
{
    public class AutoCreateTableOfContentsViewModel
    {
        public string UrlOrHtmlCode { get; set; } = "ConvertUrl";
        public string Url { get; set; } = "https://www.hiqpdf.com/html/document.html";
        public string HtmlCode { get; set; } = "";
        public string BaseUrl { get; set; } = "";

        public bool GenerateToc { get; set; } = true;
        public bool InlineToc { get; set; } = false;
        public bool UseBrowserMode { get; set; } = false;
        public bool AddPageNumbers { get; set; } = true;
        public bool CountTocPages { get; set; } = true;
        public int PageNumbersOffset { get; set; } = 0;
        public string TocTitle { get; set; } = "Table of Contents";
        public string TocSelectors { get; set; } = "";
        public string TocStyle { get; set; } = "";

        public string PageSize { get; set; } = "A4";
        public string PageOrientation { get; set; } = "Portrait";
        public string PageLayout { get; set; } = "FitBrowserWindowToPage";

        public int LeftMargin { get; set; } = 0;
        public int RightMargin { get; set; } = 0;
        public int TopMargin { get; set; } = 0;
        public int BottomMargin { get; set; } = 0;

        public int BrowserWidth { get; set; } = 1024;
        public int? BrowserHeight { get; set; } = 2048;
        public double BrowserZoom { get; set; } = 100;

        public int WaitTime { get; set; } = 2;
        public int LoadHtmlTimeout { get; set; } = 120;

        public bool CountStartPages { get; set; } = true;
        public bool AddStartPdf { get; set; } = false;
        public bool UsePageNumbersFont { get; set; } = false;
    }
}
