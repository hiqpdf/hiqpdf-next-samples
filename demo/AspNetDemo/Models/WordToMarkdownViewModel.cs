using Microsoft.AspNetCore.Http;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class WordToMarkdownViewModel
    {
        public string WordFileUrl { get; set; }
        public IFormFile WordFile { get; set; }

        public string OpenPassword { get; set; } = string.Empty;

        public string ImageMode { get; set; } = "None";
    }
}