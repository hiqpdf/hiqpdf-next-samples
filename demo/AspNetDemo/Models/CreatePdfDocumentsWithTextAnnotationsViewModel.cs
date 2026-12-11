using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class CreatePdfDocumentsWithTextAnnotationsViewModel
    {
        public PdfStandard PdfStandard { get; set; } = PdfStandard.None;

        public bool OpenPopups { get; set; } = false;
    }
}
