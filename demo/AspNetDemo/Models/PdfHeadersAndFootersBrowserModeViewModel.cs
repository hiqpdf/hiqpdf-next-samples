namespace HiQPdf_Next_AspNetDemo.Models
{
    public class PdfHeadersAndFootersBrowserModeViewModel
    {
        public string Url { get; set; } = "http://www.hiqpdf.com/html/document.html";

        public bool DisplayHeaderFooter { get; set; } = true;

        public string HeaderHtml { get; set; } = "";
        public int? HeaderHeight { get; set; } = 50;
        public bool HeaderEnabled { get; set; } = true;

        public string FooterHtml { get; set; } = "";
        public int? FooterHeight { get; set; } = 50;
        public bool FooterEnabled { get; set; } = true;
    }
}