namespace HiQPdf_Next_AspNetDemo.Models
{
    public class AutoRepeatHtmlHeaderAndFooterViewModel
    {
        public string HtmlCode { get; set; } = "";
        public string BaseUrl { get; set; } = "";


        public bool RepeatTableHeaderFooter { get; set; } = true;
    }
}