# PDF Security Settings

HiQPdf HTML to PDF Converter for .NET offers multiple options to secure the generated PDF document and to define the permitted operations on it. The security settings of the PDF document are controlled by the PdfDocumentControl.Security property. You can password-protect the PDF document with separate passwords for opening the document and for editing permissions. You can also enable or disable PDF document printing, editing and content copying. When you set a password or change the permissions, the PDF document content is encrypted using an encryption algorithm. The currently supported encryption algorithms are RC4 and AES. For each encryption algorithm, you can also set the encryption key size, which defines the encryption level. The AES algorithm supports high 128-bit and very high 256-bit encryption key sizes, while the RC4 algorithm supports low 40-bit and high 128-bit encryption key sizes.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/pdf-security-settings.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | High Resolution Printing and Document Assembly | 2 |
| `Sample2.cs` | Demo Source Code | 99 |
