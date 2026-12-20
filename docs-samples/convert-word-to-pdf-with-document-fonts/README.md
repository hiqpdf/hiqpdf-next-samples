# Convert Word to PDF with Document Fonts

The Word to PDF Converter renders the text of a document with the fonts installed on the machine, with the fonts stored in the Word document by its author and with the font files you give to the converter. This way the text keeps its look on a server where the fonts of the document are not installed.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/convert-word-to-pdf-with-document-fonts.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Use the Fonts Stored in the Word Document | 1 |
| `Sample2.cs` | Add Font Files | 1 |
| `Sample3.cs` | Add Fallback Font Files | 1 |
| `Sample4.cs` | Code Sample - Convert Word to PDF with Document Fonts | 31 |

## Sample1.cs - Use the Fonts Stored in the Word Document

```csharp
wordToPdfConverter.UseEmbeddedFonts = true;
```

## Sample2.cs - Add Font Files

```csharp
wordToPdfConverter.FontFiles.Add(Path.Combine(fontsPath, "DejaVuSerif.ttf"));
```

## Sample3.cs - Add Fallback Font Files

```csharp
wordToPdfConverter.FallbackFontFiles.Add(Path.Combine(fontsPath, "NotoSansArabic-Regular.ttf"));
```

## Sample4.cs - Code Sample - Convert Word to PDF with Document Fonts

```csharp
using System.IO;

using HiQPdf.Next;

public byte[] ConvertWordToPdfWithFonts(byte[] inputWordBytes, string fontsPath)
{
    // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
    // Licensing.SerialNumber = "your-serial-number";

    // Create a Word to PDF converter object with default settings
    WordToPdfConverter wordToPdfConverter = new WordToPdfConverter();

    // Use the fonts stored in the Word document. Word embeds the fonts of a document when the
    // option to embed fonts is on when the document is saved, so the text keeps its look where
    // the fonts are not installed. When this option is off the stored fonts are ignored and the
    // text is rendered with the installed fonts
    wordToPdfConverter.UseEmbeddedFonts = true;

    // A font file given to the converter is used for the text set in its font family, in
    // place of an installed font with the same family name or when that font is not installed
    wordToPdfConverter.FontFiles.Add(Path.Combine(fontsPath, "DejaVuSerif.ttf"));

    // A fallback font file is used for the characters that no font of the document covers,
    // such as the Arabic text of the sample document
    wordToPdfConverter.FallbackFontFiles.Add(Path.Combine(fontsPath, "NotoSansArabic-Regular.ttf"));

    // The buffer to receive the generated PDF document
    byte[] outPdfBuffer = wordToPdfConverter.ConvertToPdf(inputWordBytes);

    return outPdfBuffer;
}
```
