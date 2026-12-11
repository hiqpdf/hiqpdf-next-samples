namespace HiQPdf_Next_AspNetDemo.Models
{
    public class ConversionTriggeringModeViewModel
    {
        public string TriggeringMode { get; set; } = "Manual";
        public int WaitTime { get; set; } = 5;

        public string HtmlCode { get; set; } = "";

        public bool ExecuteScriptAfterLoad { get; set; } = false;
        public string AfterLoadScript { get; set; } = "await new Promise(resolve => setTimeout(resolve, 2000));\n" +
            "document.body.insertAdjacentHTML('beforeend', '<p style=\"color: navy; font-size: 20px\">This paragraph was added by the script executed after the page was loaded</p>');";
        public bool WaitAfterLoadScript { get; set; } = true;
    }
}
