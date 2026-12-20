# PDF Digital Signatures

HiQPdf HTML to PDF Converter allows you to add digital signatures to the generated PDF document using a certificate that contains both private and public keys. These certificates are usually stored in PFX files in PKCS#12 format.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/pdf-digital-signatures.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Digest Algorithm, Timestamp Credentials and Trusted Certificates | 5 |
| `Sample2.cs` | PDF Digital Signature Demo Source Code | 198 |

## Sample1.cs - Digest Algorithm, Timestamp Credentials and Trusted Certificates

```csharp
digitalSignature.DigestAlgorithm = PdfSignatureDigestAlgorithm.Sha384;
digitalSignature.TimestampServerUrl = "http://timestamp.example.com";
digitalSignature.TimestampServerUsername = "user";
digitalSignature.TimestampServerPassword = "password";
digitalSignature.TrustedCaCertificates = new[] { caCertificate.RawData };
```

## Sample2.cs - PDF Digital Signature Demo Source Code

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class DigitalSignaturesController : Controller
    {
        IWebHostEnvironment m_hostingEnvironment;
        public DigitalSignaturesController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        // GET: DigitalSignatures
        public ActionResult Index()
        {
            var model = new DigitalSignaturesViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult CreatePdf(DigitalSignaturesViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            // Create an HTML to PDF converter object with default settings
            HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

            string certificateFilePath = m_hostingEnvironment.ContentRootPath + "/wwwroot" + "/DemoFiles/Pfx/hiqpdf.pfx";

            if (model.KeySource == "Certificate")
            {
                // An X509Certificate2 with access to its private key: a certificate from the Windows certificate
                // store, a smartcard or a USB token. The private key stays in its store and the certificate
                // chain is built from the system stores. The sample loads the PFX as a certificate object
                X509Certificate2 certificate = LoadCertificate(certificateFilePath, "hiqpdf");
                htmlToPdfConverter.Document.DigitalSignature = new PdfDigitalSignature(certificate);
            }
            else if (model.KeySource == "External")
            {
                // External signing: the library prepares the signature and asks an IExternalDigitalSignature
                // implementation for the signature value, so the private key can stay in a hardware security
                // module or a cloud key service. The signer certificate chain is given separately.
                // This sample implementation signs with the key of the PFX certificate to show the interface
                X509Certificate2 certificate = LoadCertificate(certificateFilePath, "hiqpdf");
                htmlToPdfConverter.Document.DigitalSignature = new PdfDigitalSignature(new CertificateKeySignature(certificate), new[] { certificate.RawData });
            }
            else
            {
                htmlToPdfConverter.Document.DigitalSignature = new PdfDigitalSignature(certificateFilePath, "hiqpdf");
            }

            // optionally set digital signature field name
            htmlToPdfConverter.Document.DigitalSignature.FieldName = "HiQPdf Signature Field";

            // set digital signature information
            htmlToPdfConverter.Document.DigitalSignature.Reason = model.SignatureReason;
            htmlToPdfConverter.Document.DigitalSignature.Location = model.SignatureLocation;
            htmlToPdfConverter.Document.DigitalSignature.ContactInfo = model.SignatureContact;

            // The PAdES signature level. Auto produces PAdES B-T when a timestamp server is set and
            // PAdES B-B otherwise
            htmlToPdfConverter.Document.DigitalSignature.Profile = model.Profile;

            // An approval signature by default; a certification signature declares the
            // changes the document accepts after signing: none, form filling and signing, or also annotations
            htmlToPdfConverter.Document.DigitalSignature.CertificationLevel = model.CertificationLevel;

            // The digest algorithm of the signature
            htmlToPdfConverter.Document.DigitalSignature.DigestAlgorithm = model.DigestAlgorithm;

            // The timestamp server, for example http://timestamp.digicert.com, with the credentials of a server
            // that requires basic authentication
            if (!string.IsNullOrWhiteSpace(model.TimestampServerUrl))
            {
                htmlToPdfConverter.Document.DigitalSignature.TimestampServerUrl = model.TimestampServerUrl.Trim();
                if (!string.IsNullOrEmpty(model.TimestampServerUsername))
                {
                    htmlToPdfConverter.Document.DigitalSignature.TimestampServerUsername = model.TimestampServerUsername;
                    htmlToPdfConverter.Document.DigitalSignature.TimestampServerPassword = model.TimestampServerPassword;
                }
            }

            if (model.TrustPfxCertificate)
            {
                // Additional trusted certificate authority certificates complete the chain of a certificate whose
                // issuers are not in the certificate stores and the chains embedded by the long term profiles.
                // The self-signed sample certificate is given here as its own authority
                X509Certificate2 trustedCertificate = LoadCertificate(certificateFilePath, "hiqpdf");
                htmlToPdfConverter.Document.DigitalSignature.TrustedCaCertificates = new[] { trustedCertificate.RawData };
            }

            // enable or disable digital signature appearance in PDF page
            htmlToPdfConverter.Document.DigitalSignature.AppearanceEnabled = model.EnableAppearance;

            if (htmlToPdfConverter.Document.DigitalSignature.AppearanceEnabled)
            {
                // set digital signature appearance position in PDF document
                if (model.DisplayOnLastPage)
                {
                    // display the appearance at the bottom of the last page
                    htmlToPdfConverter.Document.DigitalSignature.Appearance.DisplayOnLastPage = true;
                    htmlToPdfConverter.Document.DigitalSignature.Appearance.BoundingRectangle =
                            new PdfRectangleF(0, htmlToPdfConverter.Document.PageSize.Height - 50, 200, 50);

                    // optionally set PDF document top margin to make the appearance more visible
                    htmlToPdfConverter.Document.Margins.Bottom = 50;
                }
                else
                {
                    // display the appearance on first page
                    htmlToPdfConverter.Document.DigitalSignature.Appearance.PageNumber = 1;
                    htmlToPdfConverter.Document.DigitalSignature.Appearance.BoundingRectangle = new PdfRectangleF(0, 0, 200, 50);

                    // optionally set PDF document top margin to make the appearance more visible
                    htmlToPdfConverter.Document.Margins.Top = 50;
                }

                // set a custom text for signature appearance
                // set the appearance text to null or empty string to display the signature information
                if (model.DisplayText)
                    htmlToPdfConverter.Document.DigitalSignature.Appearance.Text = model.SignatureText;

                // set an image for signature appearance
                if (model.DisplayImage)
                {
                    string imageFilePath = m_hostingEnvironment.ContentRootPath + "/wwwroot" + "/DemoFiles/Images/HiQPdfBanner.png";
                    // The image fills the appearance rectangle or keeps its aspect ratio inside it
                    htmlToPdfConverter.Document.DigitalSignature.Appearance.SetImage(imageFilePath, model.KeepImageAspect);
                }
            }

            // convert URL to a PDF memory buffer
            string url = model.Url;

            byte[] pdfBuffer = htmlToPdfConverter.ConvertUrlToMemory(url);

            FileResult fileResult = new FileContentResult(pdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "PdfDigitalSignature.pdf";

            return fileResult;
        }

        // Loads the sample PFX as a certificate object. On Windows the private key goes to the machine key
        // store, which needs no user profile, so the code runs in IIS application pools and in Azure App Service;
        // macOS does not support in-memory keys and uses its default key storage
        private static X509Certificate2 LoadCertificate(string certificateFilePath, string password)
        {
            X509KeyStorageFlags keyStorageFlags = OperatingSystem.IsWindows() ? X509KeyStorageFlags.MachineKeySet :
                OperatingSystem.IsMacOS() ? X509KeyStorageFlags.DefaultKeySet : X509KeyStorageFlags.EphemeralKeySet;
#if NET9_0_OR_GREATER
            return X509CertificateLoader.LoadPkcs12FromFile(certificateFilePath, password, keyStorageFlags);
#else
            return new X509Certificate2(certificateFilePath, password, keyStorageFlags);
#endif
        }
    }

    // Sample IExternalDigitalSignature implementation: produces the RSA signature value with the
    // private key of an X509Certificate2. A production implementation forwards the message to the device or
    // service that holds the key and returns the signature value it produces
    public class CertificateKeySignature : IExternalDigitalSignature
    {
        private readonly X509Certificate2 m_certificate;

        public CertificateKeySignature(X509Certificate2 certificate)
        {
            m_certificate = certificate;
        }

        public string GetSignatureAlgorithmName()
        {
            return "RSA";
        }

        public byte[] Sign(byte[] message)
        {
            using (RSA rsa = m_certificate.GetRSAPrivateKey())
            {
                return rsa.SignData(message, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
        }
    }
}
```
