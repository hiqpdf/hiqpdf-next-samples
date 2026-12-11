using Microsoft.AspNetCore.Http;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class RtfToPdfWithDocumentHeadersViewModel
    {
        public string RtfFileUrl { get; set; }
        public IFormFile RtfFile { get; set; }

        public bool UseHeaderFooterFromRtf { get; set; } = true;

        public bool AddHtmlHeader { get; set; } = false;
        public string HeaderHtmlTextBox { get; set; }
        public string HeaderHtmlBaseUrlTextBox { get; set; }

        public bool AddHtmlFooter { get; set; } = false;
        public string FooterHtmlTextBox { get; set; }
        public string FooterHtmlBaseUrlTextBox { get; set; }
    }
}
