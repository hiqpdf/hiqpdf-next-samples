using Microsoft.AspNetCore.Http;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class ConvertPdfToPdfAViewModel
    {
        public string PdfFileUrl { get; set; }
        public IFormFile PdfFile { get; set; }

        public string Password { get; set; } = string.Empty;

        public string PdfStandard { get; set; } = "PdfA2b";
        public string Output { get; set; } = "Pdf";
    }
}
