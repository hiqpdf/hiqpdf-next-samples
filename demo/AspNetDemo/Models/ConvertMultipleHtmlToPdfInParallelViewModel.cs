namespace HiQPdf_Next_AspNetDemo.Models
{
    public class ConvertMultipleHtmlToPdfInParallelViewModel
    {
        public string Url1 { get; set; } = "http://www.hiqpdf.com";
        public string Url2 { get; set; } = "https://www.hiqpdf.com/html/document.html";

        public bool AsyncParallelConversionEnabled { get; set; } = true;

        // The header and the footer of the merged document, rendered once the conversions are merged
        public bool HeaderEnabled { get; set; } = true;
        public string HeaderHtml { get; set; } = "<div style=\"font-family: Verdana, sans-serif; font-size: 14px; color: navy; padding: 10px 20px; border-bottom: 1px solid navy\">Converted in parallel, merged into one document</div>";
        public bool FooterEnabled { get; set; } = true;
        public string FooterHtml { get; set; } = "<div style=\"font-family: Verdana, sans-serif; font-size: 14px; text-align: center; padding: 10px\">Page {page_number} of {total_pages}</div>";

        public string PageSize { get; set; } = "A4";
        public string PageOrientation { get; set; } = "Portrait";
        public string PageLayout { get; set; } = "FitBrowserWindowToPage";

        public int LeftMargin { get; set; } = 0;
        public int RightMargin { get; set; } = 0;
        public int TopMargin { get; set; } = 0;
        public int BottomMargin { get; set; } = 0;

        public bool AutoBookmarks { get; set; } = false;

        public int BrowserWidth { get; set; } = 1024;
        public int? BrowserHeight { get; set; } = 2048;
        public double BrowserZoom { get; set; } = 100;

        public int WaitTime { get; set; } = 2;
        public int LoadHtmlTimeout { get; set; } = 120;

        public string OpenPassword { get; set; } = "";
        public bool AllowPrinting { get; set; } = true;
    }
}
