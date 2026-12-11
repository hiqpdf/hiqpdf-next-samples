namespace HiQPdf_Next_AspNetDemo.Models
{
    public class MarkdownToPdfViewModel
    {
        public string MarkdownSource { get; set; } = "Url";

        public string MarkdownFileUrl { get; set; }
        
        public string MarkdownString { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = string.Empty;

        public string StyleSheet { get; set; } = string.Empty;

        public bool GenerateToc { get; set; } = false;
        public bool FitWideContentToPage { get; set; } = false;

        public string PdfPageSize { get; set; } = "A4";
        public string PdfPageOrientation { get; set; } = "Portrait";
        public int MarkdownViewerZoom { get; set; } = 100;

        public int LeftMargin { get; set; } = 0;
        public int RightMargin { get; set; } = 0;
        public int TopMargin { get; set; } = 0;
        public int BottomMargin { get; set; } = 0;

        public bool HeaderEnabled { get; set; } = false;
        public string HeaderHtmlSource { get; set; } = "Url";
        public string HeaderHtml { get; set; }
        public string HeaderHtmlBaseUrl { get; set; }
        public string HeaderUrl { get; set; }
        public bool AutoSizeHeaderContentHeight { get; set; } = true;
        public int HeaderMinContentHeight { get; set; } = 0;
        public int HeaderMaxContentHeight { get; set; } = 300;
        public int? HeaderHeight { get; set; }
        public bool FitHeaderHeight { get; set; } = true;
        public bool SkipHeaderVariablesParsing { get; set; } = false;
        public int? HeaderWaitBeforeConvert { get; set; } = 0;
        public bool ShowHeaderInFirstPage { get; set; } = true;
        public bool ShowHeaderInOddPages { get; set; } = true;
        public bool ShowHeaderInEvenPages { get; set; } = true;
        public bool AutoResizeTopMargin { get; set; } = true;
        public bool ReserveHeaderSpace { get; set; } = true;

        public bool FooterEnabled { get; set; } = false;
        public string FooterHtmlSource { get; set; } = "Url";
        public string FooterHtml { get; set; }
        public string FooterHtmlBaseUrl { get; set; }
        public string FooterUrl { get; set; }
        public bool AutoSizeFooterContentHeight { get; set; } = true;
        public int FooterMinContentHeight { get; set; } = 0;
        public int FooterMaxContentHeight { get; set; } = 300;
        public int? FooterHeight { get; set; }
        public bool FitFooterHeight { get; set; } = true;
        public bool SkipFooterVariablesParsing { get; set; } = false;
        public int? FooterWaitBeforeConvert { get; set; } = 0;
        public bool ShowFooterInFirstPage { get; set; } = true;
        public bool ShowFooterInOddPages { get; set; } = true;
        public bool ShowFooterInEvenPages { get; set; } = true;
        public bool AutoResizeBottomMargin { get; set; } = true;
        public bool ReserveFooterSpace { get; set; } = true;

        public bool AddConversionInfoPage { get; set; } = false;
    }
}
