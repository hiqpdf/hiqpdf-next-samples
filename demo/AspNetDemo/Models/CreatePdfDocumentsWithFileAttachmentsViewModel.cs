using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class CreatePdfDocumentsWithFileAttachmentsViewModel
    {
        public PdfStandard PdfStandard { get; set; } = PdfStandard.None;

        public string IconColor { get; set; } = "Default";
        public bool AddToAttachmentsPanel { get; set; } = false;
    }
}
