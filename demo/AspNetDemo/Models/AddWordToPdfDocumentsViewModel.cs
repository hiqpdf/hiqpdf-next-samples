using Microsoft.AspNetCore.Http;
using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class AddWordToPdfDocumentsViewModel
    {
        public string WordFileUrl { get; set; }
        public IFormFile WordFile { get; set; }

        public float ElementX { get; set; } = 0;
        public float ElementWidth { get; set; } = 0;
        public double ElementZoom { get; set; } = 100;

        public bool FitWideContentToPage { get; set; } = false;
        public bool GenerateDocumentOutline { get; set; } = true;
        public bool UseEmbeddedFonts { get; set; } = true;

        public PdfStandard PdfStandard { get; set; } = PdfStandard.None;
    }
}
