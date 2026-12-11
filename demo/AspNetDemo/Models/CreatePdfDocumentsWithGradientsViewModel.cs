using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class CreatePdfDocumentsWithGradientsViewModel
    {
        public PdfStandard PdfStandard { get; set; } = PdfStandard.None;

        public float FillOpacity { get; set; } = 1f;
    }
}
