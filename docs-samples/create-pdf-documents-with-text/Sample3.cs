PdfFont textFont = PdfFontManager.CreateFont(Path.Combine(fontsPath, "DejaVuSerif.ttf"), 12f);

string missingCharacters = textFont.GetMissingCharacters(text);
if (missingCharacters.Length > 0)
{
    // Switch to a font that has the characters of the text
    Console.WriteLine("Characters the font cannot show: {0}", missingCharacters);
    textFont = PdfFontManager.CreateFont(Path.Combine(fontsPath, "NotoSansSymbols.ttf"), 12f);
}

pdfDocument.AddText(new PdfTextElement(text, textFont));
