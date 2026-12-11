namespace HiQPdf_Next_AspNetDemo.Models
{
    public class RetrieveHtmlElementPositionsViewModel
    {
        public string HtmlPageSource { get; set; } = "Html";

        public string HtmlString { get; set; }
        public string BaseUrl { get; set; }
        public string Url { get; set; }

        public string RetrieveElementsInfoSelector { get; set; } = "h1, h2, h3, h4";
        public bool EnableElementsInfoSelector { get; set; } = true;
        public bool GenerateToc { get; set; } = false;
        public int? WaitBeforeConvert { get; set; } = 0;

        public bool HideElements { get; set; } = false;
        public string HiddenElementsSelector { get; set; } = "h4";
    }
}
