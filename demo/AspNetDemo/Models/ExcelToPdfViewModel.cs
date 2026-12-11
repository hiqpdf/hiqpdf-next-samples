using Microsoft.AspNetCore.Http;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class ExcelToPdfViewModel
    {
        public string ExcelFileUrl { get; set; }
        public IFormFile ExcelFile { get; set; }

        public bool KeepColumnWidths { get; set; } = true;
        public bool KeepRowHeights { get; set; } = true;

        public string PdfPageSettingsMode { get; set; } = "FromExcelDocument";
        public bool UseFirstWorksheetPageSettings { get; set; } = true;

        public bool ConvertOnlyFirstWorksheet { get; set; } = false;
        public bool PageBreakBetweenWorksheets { get; set; } = true;
        public bool DisplayWorksheetTitle { get; set; } = true;
        public bool FitWideContentToPage { get; set; } = true;
        public bool UsePrintLayoutFromExcel { get; set; } = true;
        public bool UsePrintSettingsFromExcel { get; set; } = true;
        public bool UseHeaderFooterFromExcel { get; set; } = true;
        public bool RecalculateFormulas { get; set; } = false;

        public string PdfPageSize { get; set; } = "A4";
        public string PdfPageOrientation { get; set; } = "Portrait";
        public int ExcelViewerZoom { get; set; } = 100;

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
