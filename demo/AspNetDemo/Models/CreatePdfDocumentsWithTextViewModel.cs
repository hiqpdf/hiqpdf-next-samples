using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class CreatePdfDocumentsWithTextViewModel
    {
        public PdfStandard PdfStandard { get; set; } = PdfStandard.None;

        public float Leading { get; set; } = 0;
        public bool AddPageNumbers { get; set; } = true;
        public int PageNumberOffset { get; set; } = 0;
        public int TotalPagesOffset { get; set; } = 0;
        public bool ReportRenderedPages { get; set; } = true;
    }
}
