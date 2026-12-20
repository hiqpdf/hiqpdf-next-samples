# Create PDF Documents

You can create PDF documents programmatically by adding text, images and other types of elements. The generated PDF can be saved either in memory or as a file and can be further processed using the PdfEditor component. You can enhance the generated PDF by adding security features such as encryption, permissions or a digital signature as well as custom headers and footers or visual elements like stamps and shapes.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/create-pdf-documents.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Create, Render Elements and Save PDF Documents | 2 |
| `Sample2.cs` | Create, Render Elements and Save PDF Documents | 9 |
| `Sample3.cs` | Add New PDF Pages | 2 |
| `Sample4.cs` | Add New PDF Pages | 5 |
| `Sample5.cs` | Add New PDF Pages | 6 |
| `Sample6.cs` | Save the PDF Document | 4 |
| `Sample7.cs` | Save the PDF Document | 2 |
| `Sample8.cs` | Save the PDF Document | 1 |
| `Sample9.cs` | Save the PDF Document | 1 |
| `Sample10.cs` | Dispose the PdfDocument | 2 |
| `Sample11.cs` | Dispose the PdfDocument | 3 |
| `Sample12.cs` | Code Sample - Create PDF Documents with Text and Images | 232 |

## Sample1.cs - Create, Render Elements and Save PDF Documents

```csharp
// Create a new PDF document with the default settings
using PdfDocument pdfDocument = new PdfDocument();
```

## Sample2.cs - Create, Render Elements and Save PDF Documents

```csharp
PdfDocumentCreateSettings pdfCreateSettings = new PdfDocumentCreateSettings()
{
  PageSize = PdfPageSize.A4,
  PageOrientation = PdfPageOrientation.Portrait,
  Margins = new PdfMargins(36, 36, 36, 36)
};

// Create a new PDF document with the specified settings
using PdfDocument pdfDocument = new PdfDocument(pdfCreateSettings);
```

## Sample3.cs - Add New PDF Pages

```csharp
// Add a new PDF page with current settings
pdfDocument.AddPage();
```

## Sample4.cs - Add New PDF Pages

```csharp
// The margins of the pages added next
pdfDocument.Margins = new PdfMargins(100, 100, 100, 100);

// A landscape A4 page; the pages added next keep this size
pdfDocument.AddPage(PdfPageSize.A4, PdfPageOrientation.Landscape);
```

## Sample5.cs - Add New PDF Pages

```csharp
// A 210 x 99 mm page, the millimeters converted to points
const float pointsPerMillimeter = 72f / 25.4f;
PdfPageSize customPageSize = new PdfPageSize(210 * pointsPerMillimeter, 99 * pointsPerMillimeter);

pdfDocument.AddPage(customPageSize, PdfPageOrientation.Portrait);
Console.WriteLine("Page size in points: {0} x {1}", customPageSize.WidthF, customPageSize.HeightF);
```

## Sample6.cs - Save the PDF Document

```csharp
string outputPath = Path.Combine(outputDir, "GeneratedDocument.pdf");

// Save the document to disk
pdfDocument.SaveToFile(outputPath);
```

## Sample7.cs - Save the PDF Document

```csharp
// Save the document to a memory buffer
byte[] pdfBytes = pdfDocument.Save();
```

## Sample8.cs - Save the PDF Document

```csharp
await pdfDocument.SaveToFileAsync(outputPath);
```

## Sample9.cs - Save the PDF Document

```csharp
byte[] pdfBytes = await pdfDocument.SaveAsync();
```

## Sample10.cs - Dispose the PdfDocument

```csharp
// Save will dispose the document automatically
byte[] buffer = pdfDocument.Save();
```

## Sample11.cs - Dispose the PdfDocument

```csharp
PdfDocument pdfDocument = new PdfDocument();
byte[] buffer = pdfDocument.Save();
pdfDocument.Dispose();
```

## Sample12.cs - Code Sample - Create PDF Documents with Text and Images

```csharp
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class CreatePdfDocumentsController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;

        public CreatePdfDocumentsController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = new CreatePdfDocumentsViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult CreatePdf(CreatePdfDocumentsViewModel model)
        {
            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            PdfDocumentCreateSettings pdfCreateSettings = new PdfDocumentCreateSettings()
            {
                PageSize = PdfPageSize.A4,
                PageOrientation = PdfPageOrientation.Portrait,
                Margins = new PdfMargins(36, 36, 36, 36)
            };

            // Create a new PDF document with the specified settings
            using PdfDocument pdfDocument = new PdfDocument(pdfCreateSettings);

            const int xLeft = 0;
            const int ySeparator = 15;
            int crtYPos = 0;

            string imagesPath = GetDemoImagesPath();
            string fontsPath = GetDemoFontsPath();
            string textsPath = GetDemoTextsPath();

            // Each section title in this demo uses a different standard font so
            // the showcase exercises multiple font families/styles/colors in the
            // same document
            PdfFont fontHelveticaBoldUnderlineBlack = PdfFontManager.CreateStandardFont(
                PdfStandardFont.Helvetica, 16f, PdfFontStyle.Bold | PdfFontStyle.Underline, PdfColor.Black);
            PdfFont fontCourierBoldItalicGreen = PdfFontManager.CreateStandardFont(
                PdfStandardFont.Courier, 16f, PdfFontStyle.Bold | PdfFontStyle.Italic, PdfColor.Green);
            PdfFont fontCourierBoldBlue = PdfFontManager.CreateStandardFont(
                PdfStandardFont.Courier, 16f, PdfFontStyle.Bold, PdfColor.Blue);
            PdfFont fontCourierNormalPurple = PdfFontManager.CreateStandardFont(
                PdfStandardFont.Courier, 16f, PdfFontStyle.Normal, PdfColor.Purple);

            // ===== Section 1: Transparent PNG with custom width =====
            PdfTextElement pdfTitle1 = new PdfTextElement(
                "Transparent PNG Image with Custom Width", fontHelveticaBoldUnderlineBlack)
            {
                X = xLeft,
                Y = crtYPos
            };
            crtYPos = (int)pdfDocument.AddText(pdfTitle1).LastPageRectangle.Bounds.Bottom + ySeparator;

            PdfImageElement pdfPngImage = new PdfImageElement(Path.Combine(imagesPath, "transparent.png"))
            {
                X = xLeft,
                Y = crtYPos,
                Width = 150
            };
            crtYPos = (int)pdfDocument.AddImage(pdfPngImage).BoundingBox.Bottom + ySeparator;

            // ===== Section 2: JPEG with custom height =====
            PdfTextElement pdfTitle2 = new PdfTextElement(
                "JPEG Image with Custom Height", fontCourierBoldItalicGreen)
            {
                X = xLeft,
                Y = crtYPos
            };
            crtYPos = (int)pdfDocument.AddText(pdfTitle2).LastPageRectangle.Bounds.Bottom + ySeparator;

            // Ensure there is enough vertical space on the current page for the image.
            // Add a new page and reset Y position if needed
            EnsureSpaceOnPage(ref crtYPos, 200, pdfDocument);

            PdfImageElement pdfJpgImage = new PdfImageElement(Path.Combine(imagesPath, "image.jpg"))
            {
                X = xLeft,
                Y = crtYPos,
                Height = 150
            };
            crtYPos = (int)pdfDocument.AddImage(pdfJpgImage).BoundingBox.Bottom + ySeparator;

            // ===== Section 3: Multi-page Unicode text with per-page blue border =====
            PdfTextElement pdfTitle3 = new PdfTextElement(
                "Multi Page Unicode Text with Custom Font", fontCourierBoldBlue)
            {
                Y = crtYPos,
                Alignment = PdfTextAlignment.Center
            };
            crtYPos = (int)pdfDocument.AddText(pdfTitle3).LastPageRectangle.Bounds.Bottom + ySeparator;

            string alphabetFilePath = Path.Combine(textsPath, "Alphabet.txt");
            string alfabetString = System.IO.File.ReadAllText(alphabetFilePath);

            // Load the Unicode TrueType font used for the long alphabet body text
            string fontFilePath = Path.Combine(fontsPath, "DejaVuSerif.ttf");
            PdfBaseFont baseFont = PdfFontManager.CreateBaseFont(fontFilePath);
            PdfFont trueTypeFont = PdfFontManager.CreateFont(baseFont, 16f,
                PdfFontStyle.Normal, PdfColor.Black);

            // Long Unicode text using the TrueType font, allowing continuation on next pages.
            // The OnAfterPageRender callback draws a blue rectangle around the rendered area on
            // each page the text spans
            PdfTextElement pdfText1 = new PdfTextElement(alfabetString, trueTypeFont)
            {
                X = xLeft,
                Y = crtYPos,
                Alignment = PdfTextAlignment.Left,
                ContinueOnNextPage = true
            };

            pdfText1.OnAfterPageRender = info =>
            {
                var bounds = info.RenderedRectangle.Bounds;
                PdfRectangleElement border = new PdfRectangleElement(bounds.X, bounds.Y,
                    bounds.Width, bounds.Height + 5)
                {
                    BorderColor = PdfColor.Blue,
                };
                pdfDocument.AddRectangle(border);
            };

            pdfDocument.AddText(pdfText1);

            // ===== Section 4: Same text on landscape pages, centered, per-page purple border =====
            pdfDocument.AddPage(PdfPageSize.A4, PdfPageOrientation.Landscape);
            crtYPos = 0;

            PdfTextElement pdfText2 = new PdfTextElement(alfabetString, trueTypeFont)
            {
                X = xLeft,
                Y = crtYPos,
                Alignment = PdfTextAlignment.Center,
                ContinueOnNextPage = true
            };

            pdfText2.OnAfterPageRender = info =>
            {
                var bounds = info.RenderedRectangle.Bounds;
                PdfRectangleElement border = new PdfRectangleElement(bounds.X, bounds.Y,
                    bounds.Width, bounds.Height + 5)
                {
                    BorderColor = PdfColor.Purple,
                };
                pdfDocument.AddRectangle(border);
            };

            pdfDocument.AddText(pdfText2);

            // ===== Section 5: Right-to-left text =====
            pdfDocument.AddPage();
            crtYPos = 0;

            PdfTextElement rtlTitle = new PdfTextElement(
                "Add Right to Left Text", fontCourierNormalPurple)
            {
                X = xLeft,
                Y = crtYPos
            };
            crtYPos = (int)pdfDocument.AddText(rtlTitle).LastPageRectangle.Bounds.Bottom + ySeparator;

            string rtlFilePath = Path.Combine(textsPath, "RightToLeft.txt");
            string rtlString = System.IO.File.ReadAllText(rtlFilePath);

            string rtlFontFilePath = Path.Combine(fontsPath, "NotoSansArabic-Regular.ttf");
            PdfFont rtlTrueTypeFont = PdfFontManager.CreateFont(rtlFontFilePath, 16f,
                PdfFontStyle.Normal, PdfColor.Black);

            PdfTextElement pdfTextRtl = new PdfTextElement(rtlString, rtlTrueTypeFont)
            {
                X = xLeft,
                Y = crtYPos,
                Direction = PdfTextDirection.RightToLeft
            };
            pdfDocument.AddText(pdfTextRtl);

            // Save to memory buffer
            byte[] outPdfBuffer = pdfDocument.Save();

            // Send PDF to browser
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "PdfDocument.pdf";

            return fileResult;
        }

        private void EnsureSpaceOnPage(ref int crtYPos, int requestedHeight, PdfDocument pdfDocument)
        {
            if (crtYPos + requestedHeight > pdfDocument.ContentHeight)
            {
                pdfDocument.AddPage();
                crtYPos = 0;
            }
        }

        private string GetDemoFilesPath()
        {
            return m_hostingEnvironment.ContentRootPath + "/wwwroot" + "/DemoFiles/";
        }

        private string GetDemoImagesPath()
        {
            return Path.Combine(GetDemoFilesPath(), "Images");
        }

        private string GetDemoFontsPath()
        {
            return Path.Combine(GetDemoFilesPath(), "Fonts");
        }

        private string GetDemoTextsPath()
        {
            return Path.Combine(GetDemoFilesPath(), "Text");
        }
    }
}
```
