using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class ConvertHtmlToPdfViewModel
    {
        public string Url { get; set; } = "http://www.hiqpdf.com";
        public string UrlOrHtmlCode { get; set; } = "ConvertUrl";
        public string HtmlCode { get; set; } = "Please enter the <strong>HTML code</strong> to convert and the <em>base URL</em> to access external <strong>images</strong>, <strong>scripts</strong> and <strong>CSS</strong> files having relative URLs in the HTML code to convert";
        public string BaseUrl { get; set; } = "";

        public string PageSize { get; set; } = "A4";
        public string PageOrientation { get; set; } = "Portrait";
        public string PageLayout { get; set; } = "FitBrowserWindowToPage";
        public bool SinglePage { get; set; } = false;

        public int LeftMargin { get; set; } = 0;
        public int RightMargin { get; set; } = 0;
        public int TopMargin { get; set; } = 0;
        public int BottomMargin { get; set; } = 0;

        public PdfStandard PdfStandard { get; set; } = PdfStandard.None;

        public int BrowserWidth { get; set; } = 1024;
        public int? BrowserHeight { get; set; } = 2048;
        public double BrowserZoom { get; set; } = 100;

        public int WaitTime { get; set; } = 2;
        public int LoadHtmlTimeout { get; set; } = 120;

        public bool LoadLazyImages { get; set; } = true;
        public string LazyImagesLoadMode { get; set; } = "Browser";

        public string MediaType { get; set; } = "Screen";

        public bool PrintBackgrounds { get; set; } = true;

        public bool JavaScriptEnabled { get; set; } = true;

        public string OpenPassword { get; set; } = "";
        public bool AllowPrinting { get; set; } = true;
        public bool OpenInline { get; set; } = false;

        public bool PreferCssPageSize { get; set; } = false;
        public int PageNumberLimit { get; set; } = 0;
        public bool LocalFilesEnabled { get; set; } = true;
        public bool LocalhostEnabled { get; set; } = true;
        public bool UncPathEnabled { get; set; } = true;
    }
}
