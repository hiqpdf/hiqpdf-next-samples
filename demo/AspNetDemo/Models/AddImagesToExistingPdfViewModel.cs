using Microsoft.AspNetCore.Http;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class AddImagesToExistingPdfViewModel
    {
        public string PdfFileUrl { get; set; }
        public IFormFile PdfFile { get; set; }

        public string UserPassword { get; set; } = string.Empty;
        public string OwnerPassword { get; set; } = string.Empty;

        public bool AddTallImage { get; set; } = true;
        public bool ContinueOnNextPage { get; set; } = true;
        public bool InsertContinuationPages { get; set; } = true;
    }
}
