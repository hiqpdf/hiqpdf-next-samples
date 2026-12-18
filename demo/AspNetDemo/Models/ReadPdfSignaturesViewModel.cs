using Microsoft.AspNetCore.Http;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class ReadPdfSignaturesViewModel
    {
        public string PdfFileUrl { get; set; }
        public IFormFile PdfFile { get; set; }

        public string Password { get; set; } = string.Empty;
    }
}
