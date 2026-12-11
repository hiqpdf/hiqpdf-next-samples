using Microsoft.AspNetCore.Http;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class WordToPdfWithOutlineAndAttachmentsViewModel
    {
        public string WordFileUrl { get; set; }
        public IFormFile WordFile { get; set; }

        public bool GenerateDocumentOutline { get; set; } = true;
        public bool AddCustomBookmarks { get; set; } = true;
        public bool SetOpenAction { get; set; } = true;
        public bool AttachSourceDocument { get; set; } = true;
        public bool AddStartPdf { get; set; } = false;

        public string PageMode { get; set; } = "Outlines";
    }
}
