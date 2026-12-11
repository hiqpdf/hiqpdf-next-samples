namespace HiQPdf_Next_AspNetDemo.Models
{
    public class PdfSecuritySettingsViewModel
    {
        public string Url { get; set; } = "http://www.hiqpdf.com";

        public string EncryptionMode { get; set; } = "RC4";
        public string EncryptionLevel { get; set; } = "High";

        public string OpenPassword { get; set; } = string.Empty;
        public string PermissionsPassword { get; set; } = string.Empty;

        public bool AllowPrint { get; set; } = true;
        public bool AllowCopy { get; set; } = true;
        public bool AllowEdit { get; set; } = true;
        public bool AllowEditAnnotations { get; set; } = true;
        public bool AllowFillForms { get; set; } = true;

        public bool AllowHighResolutionPrinting { get; set; } = true;
        public bool AllowAssembling { get; set; } = true;
    }
}
