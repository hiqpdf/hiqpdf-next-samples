using Microsoft.AspNetCore.Http;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class ExcelToMarkdownViewModel
    {
        public string ExcelFileUrl { get; set; }
        public IFormFile ExcelFile { get; set; }

        public string OpenPassword { get; set; } = string.Empty;

        public bool ConvertOnlyFirstWorksheet { get; set; } = false;
        public bool DisplayWorksheetTitle { get; set; } = true;
        public bool RecalculateFormulas { get; set; } = false;
        public string ImageMode { get; set; } = "None";
    }
}