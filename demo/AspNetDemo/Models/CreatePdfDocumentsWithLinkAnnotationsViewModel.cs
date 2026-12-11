using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class CreatePdfDocumentsWithLinkAnnotationsViewModel
    {
        public PdfStandard PdfStandard { get; set; } = PdfStandard.None;

        public PdfLinkHighlightMode HighlightMode { get; set; } = PdfLinkHighlightMode.Invert;
    }
}
