using Microsoft.AspNetCore.Http;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class ApplyRedactionAnnotationsViewModel
    {
        public string PdfFileUrl { get; set; }
        public IFormFile PdfFile { get; set; }

        public string UserPassword { get; set; } = string.Empty;
        public string OwnerPassword { get; set; } = string.Empty;

        public bool RedactPersonalData { get; set; } = false;

        public bool RemoveMetadata { get; set; } = true;
        public bool RemoveJavaScript { get; set; } = true;
    }
}
