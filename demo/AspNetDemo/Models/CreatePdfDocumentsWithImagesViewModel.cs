using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class CreatePdfDocumentsWithImagesViewModel
    {
        public PdfStandard PdfStandard { get; set; } = PdfStandard.None;

        public bool AddTallImage { get; set; } = true;
        public bool ContinueOnNextPage { get; set; } = true;
    }
}
