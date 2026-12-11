using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Models
{
    public class DigitalSignaturesViewModel
    {
        public string Url { get; set; } = "http://www.hiqpdf.com";

        public string SignatureReason { get; set; } = "Verify Authenticity";
        public string SignatureLocation { get; set; } = "HiQPdf Office Computer";
        public string SignatureContact { get; set; } = "Contact HiQPdf Software";

        // PAdES baseline profile; the long-term profiles need the timestamp server
        public PdfDigitalSignatureProfile Profile { get; set; } = PdfDigitalSignatureProfile.Auto;

        // Approval signature or certification signature with the changes allowed after signing
        public PdfCertificationLevel CertificationLevel { get; set; } = PdfCertificationLevel.NotCertified;

        public string TimestampServerUrl { get; set; } = string.Empty;

        // Where the signing key comes from: the PFX file, an X509Certificate2 object or an
        // IExternalDigitalSignature implementation
        public string KeySource { get; set; } = "Pfx";

        public bool EnableAppearance { get; set; } = true;
        public bool DisplayOnLastPage { get; set; } = false;

        public bool DisplayText { get; set; } = true;
        public string SignatureText { get; set; } = "My Digital Signature Text";
        public bool DisplayImage { get; set; } = true;

        public PdfSignatureDigestAlgorithm DigestAlgorithm { get; set; } = PdfSignatureDigestAlgorithm.Sha256;
        public bool KeepImageAspect { get; set; } = true;
        public string TimestampServerUsername { get; set; } = string.Empty;
        public string TimestampServerPassword { get; set; } = string.Empty;
        public bool TrustPfxCertificate { get; set; } = false;
    }
}
