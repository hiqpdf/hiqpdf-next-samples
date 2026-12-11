namespace HiQPdf_Next_AspNetDemo.Models
{
    public class PdfViewerSettingsViewModel
    {
        public string Url { get; set; } = "http://www.hiqpdf.com";

        public string PageMode { get; set; } = "Default";
        public string PageLayout { get; set; } = "One Column";

        public bool HideMenuBar { get; set; } = false;
        public bool HideToolbar { get; set; } = false;
        public bool HideWindowUI { get; set; } = false;

        public bool DisplayDocTitle { get; set; } = false;

        public bool CenterWindow { get; set; } = false;
        public bool FitWindow { get; set; } = false;
        public string ExitFullScreenPageMode { get; set; } = "None";
        public string Direction { get; set; } = "LeftToRight";
        public string PrintScaling { get; set; } = "AppDefault";
    }
}
