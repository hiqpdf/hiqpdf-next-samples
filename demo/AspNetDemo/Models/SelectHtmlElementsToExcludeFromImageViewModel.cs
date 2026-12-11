namespace HiQPdf_Next_AspNetDemo.Models
{
    public class SelectHtmlElementsToExcludeFromImageViewModel
    {
        public string HtmlPageSource { get; set; } = "Html";

        public string HtmlString { get; set; }
        public string BaseUrl { get; set; }
        public string Url { get; set; }

        public string ExcludedElementsSelector { get; set; } = "#ExcludedHtmlElement";
        public bool EnableExcludedElementsSelector { get; set; } = true;
        public bool RemoveExcludedElements { get; set; } = true;
    }
}