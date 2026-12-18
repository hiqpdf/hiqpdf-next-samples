PdfStandardConversionResult result = pdfStandardConverter.Result;

Console.WriteLine("Standard: {0}", result.PdfStandard);
Console.WriteLine("Embedded fonts: {0}", string.Join(", ", result.FontsEmbedded));
Console.WriteLine("Removed attachments: {0}", string.Join(", ", result.AttachmentsRemoved));

if (result.HasRemainingIssues)
{
    // The converted document was returned but does not fully meet the standard
    foreach (string issue in result.RemainingIssues)
        Console.WriteLine("Issue: {0}", issue);
}
