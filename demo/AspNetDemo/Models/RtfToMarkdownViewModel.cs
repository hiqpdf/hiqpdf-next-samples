using Microsoft.AspNetCore.Http;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class RtfToMarkdownViewModel
    {
        public string RtfFileUrl { get; set; }
        public IFormFile RtfFile { get; set; }

        public string ImageMode { get; set; } = "None";
    }
}