using Microsoft.AspNetCore.Http;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class WordToPdfWithFontsViewModel
    {
        public string WordFileUrl { get; set; }
        public IFormFile WordFile { get; set; }

        public bool UseEmbeddedFonts { get; set; } = true;
        public bool UseFontFile { get; set; } = true;
        public bool UseFallbackFontFile { get; set; } = true;
    }
}
