# Convert RTF to PDF with Document Headers and Footers

The RTF to PDF Converter renders the running header and footer of the RTF document on the PDF pages, with the page number and page count fields they contain and with a different first page when the document has one. The feature is controlled by the RtfToPdfDocumentOptions.UseHeaderFooterFromRtf property, which is true by default.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/convert-rtf-to-pdf-with-document-headers-and-footers.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Use the Header and Footer of the RTF Document | 1 |
| `Sample2.cs` | Replace the Document Header or Footer | 3 |
| `Sample3.cs` | Code Sample - Convert RTF to PDF with Document Headers and Footers | 38 |

## Sample1.cs - Use the Header and Footer of the RTF Document

```csharp
rtfToPdfConverter.PdfDocumentOptions.UseHeaderFooterFromRtf = true;
```

## Sample2.cs - Replace the Document Header or Footer

```csharp
rtfToPdfConverter.PdfDocumentOptions.PdfHtmlFooter.Html = footerHtml;
rtfToPdfConverter.PdfDocumentOptions.PdfHtmlFooter.HtmlBaseUrl = footerHtmlBaseUrl;
rtfToPdfConverter.PdfDocumentOptions.PdfHtmlFooter.AutoSizeContentHeight = true;
```

## Sample3.cs - Code Sample - Convert RTF to PDF with Document Headers and Footers

```csharp
using HiQPdf.Next;

public byte[] ConvertRtfToPdfWithDocumentHeaders(byte[] inputRtfBytes, bool useHeaderFooterFromRtf,
    string headerHtml, string footerHtml, string htmlBaseUrl)
{
    // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
    // Licensing.SerialNumber = "your-serial-number";

    // Create a RTF to PDF converter object with default settings
    RtfToPdfConverter rtfToPdfConverter = new RtfToPdfConverter();

    // Render the header and the footer of the RTF document on the PDF pages, with the page
    // number and page count fields they contain and with a different first page when the
    // document has one. A HTML header or footer set in the converter takes the place of the
    // document one
    rtfToPdfConverter.PdfDocumentOptions.UseHeaderFooterFromRtf = useHeaderFooterFromRtf;

    if (!string.IsNullOrEmpty(headerHtml))
    {
        // A HTML header set in the converter takes the place of the document header
        rtfToPdfConverter.PdfDocumentOptions.PdfHtmlHeader.Html = headerHtml;
        rtfToPdfConverter.PdfDocumentOptions.PdfHtmlHeader.HtmlBaseUrl = htmlBaseUrl;
        rtfToPdfConverter.PdfDocumentOptions.PdfHtmlHeader.AutoSizeContentHeight = true;
    }

    if (!string.IsNullOrEmpty(footerHtml))
    {
        // A HTML footer set in the converter takes the place of the document footer
        rtfToPdfConverter.PdfDocumentOptions.PdfHtmlFooter.Html = footerHtml;
        rtfToPdfConverter.PdfDocumentOptions.PdfHtmlFooter.HtmlBaseUrl = htmlBaseUrl;
        rtfToPdfConverter.PdfDocumentOptions.PdfHtmlFooter.AutoSizeContentHeight = true;
    }

    // The buffer to receive the generated PDF document
    byte[] outPdfBuffer = rtfToPdfConverter.ConvertToPdf(inputRtfBytes);

    return outPdfBuffer;
}
```
