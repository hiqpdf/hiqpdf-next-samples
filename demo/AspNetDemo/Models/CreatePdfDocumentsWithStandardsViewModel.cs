using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class CreatePdfDocumentsWithStandardsViewModel
    {
        public PdfStandard PdfStandard { get; set; } = PdfStandard.None;
    }
}
