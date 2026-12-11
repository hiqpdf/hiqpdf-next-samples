namespace HiQPdf_Next_AspNetDemo.Models
{
    public class MergeMultipleHtmlToPdfViewModel
    {
        public string Url1 { get; set; } = "http://www.hiqpdf.com";
        public string Url2 { get; set; } = "https://www.hiqpdf.com/html/document.html";

        // Continue: the second document starts where the first one ends; NewPage: it starts on a new page
        public string SecondDocumentStart { get; set; } = "NewPage";

        public string PageSize { get; set; } = "A4";
        public string PageOrientation { get; set; } = "Portrait";
        public string PageLayout { get; set; } = "FitBrowserWindowToPage";

        public int LeftMargin { get; set; } = 0;
        public int RightMargin { get; set; } = 0;
        public int TopMargin { get; set; } = 0;
        public int BottomMargin { get; set; } = 0;

        // None, Document (one table of contents for the whole document) or EachDocument (one for each HTML document)
        public string TableOfContents { get; set; } = "None";
        // Inline (at the start of each document) or SeparatePages (on its own pages before each document, when the
        // document starts on a new page)
        public string TocPlacement { get; set; } = "Inline";
        public bool AutoBookmarks { get; set; } = false;

        public int BrowserWidth { get; set; } = 1024;
        public int? BrowserHeight { get; set; } = 2048;

        public int WaitTime { get; set; } = 2;
        public int LoadHtmlTimeout { get; set; } = 120;

        public string OpenPassword { get; set; } = "";
        public bool AllowPrinting { get; set; } = true;
    }
}
