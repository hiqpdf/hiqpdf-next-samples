namespace HiQPdf_Next_AspNetDemo.Models
{
    public class HtmlToMarkdownViewModel
    {
        public string UrlOrHtmlCode { get; set; } = "ConvertUrl";
        public string Url { get; set; } = "http://www.hiqpdf.com";
        public string HtmlCode { get; set; } = "Please enter the <strong>HTML code</strong> to convert and the <em>base URL</em> to access external <strong>images</strong>, <strong>scripts</strong> and <strong>CSS</strong> files having relative URLs in the HTML code to convert";
        public string BaseUrl { get; set; } = "";

        public bool IncludeLinks { get; set; } = true;
        public string ImageMode { get; set; } = "Link";

        public int BrowserWidth { get; set; } = 1024;

        public int WaitTime { get; set; } = 0;
        public int LoadHtmlTimeout { get; set; } = 120;
    }
}