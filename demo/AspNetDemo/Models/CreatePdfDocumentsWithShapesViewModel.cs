using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class CreatePdfDocumentsWithShapesViewModel
    {
        public PdfStandard PdfStandard { get; set; } = PdfStandard.None;

        public float LineOpacity { get; set; } = 1;
        public float CornerRadius { get; set; } = 12;
        public float CircleRadius { get; set; } = 30;
        public float ArcStartAngle { get; set; } = 20;
        public float ArcSweepAngle { get; set; } = 200;
    }
}
