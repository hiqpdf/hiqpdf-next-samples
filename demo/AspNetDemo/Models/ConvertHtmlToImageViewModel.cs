namespace HiQPdf_Next_AspNetDemo.Models
{
    public class ConvertHtmlToImageViewModel
    {
        public string UrlOrHtmlCode { get; set; } = "ConvertUrl";
        public string Url { get; set; } = "http://www.hiqpdf.com";
        public string HtmlCode { get; set; } = "Please enter the <strong>HTML code</strong> to convert and the <em>base URL</em> to access external <strong>images</strong>, <strong>scripts</strong> and <strong>CSS</strong> files having relative URLs in the HTML code to convert";
        public string BaseUrl { get; set; } = "";

        public string ImageFormat { get; set; } = "PNG";
        public int Resolution { get; set; } = 96;

        public int BrowserWidth { get; set; } = 1024;
        public int? BrowserHeight { get; set; } = 2048;
        public bool AutoResizeViewerHeight { get; set; } = false;

        public bool ConvertEntirePage { get; set; } = true;
        public string ConvertEntirePageMode { get; set; } = "Browser";

        public int WaitTime { get; set; } = 2;
        public int LoadHtmlTimeout { get; set; } = 120;
    }
}