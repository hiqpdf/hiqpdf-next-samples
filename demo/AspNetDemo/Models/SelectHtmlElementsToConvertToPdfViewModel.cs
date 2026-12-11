namespace HiQPdf_Next_AspNetDemo.Models
{
    public class SelectHtmlElementsToConvertToPdfViewModel
    {
        public string HtmlPageSource { get; set; } = "Html";

        public string HtmlString { get; set; }
        public string BaseUrl { get; set; }
        public string Url { get; set; }

        public string ConvertedElementsSelector { get; set; } = "#ConvertedHtmlElement";
        public bool EnableElementsSelector { get; set; } = true;
        public bool RemoveUnselectedElements { get; set; } = true;
        public bool AutoResizePdfPageHeight { get; set; } = false;
    }
}