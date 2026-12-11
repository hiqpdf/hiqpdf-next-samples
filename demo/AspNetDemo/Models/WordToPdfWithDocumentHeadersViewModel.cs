using Microsoft.AspNetCore.Http;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class WordToPdfWithDocumentHeadersViewModel
    {
        public string WordFileUrl { get; set; }
        public IFormFile WordFile { get; set; }

        public bool UseHeaderFooterFromWord { get; set; } = true;

        public bool AddHtmlHeader { get; set; } = false;
        public string HeaderHtmlTextBox { get; set; }
        public string HeaderHtmlBaseUrlTextBox { get; set; }

        public bool AddHtmlFooter { get; set; } = false;
        public string FooterHtmlTextBox { get; set; }
        public string FooterHtmlBaseUrlTextBox { get; set; }
    }
}
