using HiQPdf.Next;

namespace HiQPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- WordToMarkdown [arguments]
    public static class WordToMarkdown
    {
        public static void Run(string[] args)
        {
            // Set the serial number from an environment variable; without it the library runs in demo mode.
            string? serialNumber = Environment.GetEnvironmentVariable("HIQPDF_SERIAL_NUMBER");
            if (!string.IsNullOrEmpty(serialNumber))
                Licensing.SerialNumber = serialNumber;

            string docx = args.Length > 0 ? args[0] : SampleFiles.Input("Word_Document.docx");

            var converter = new WordToMarkdownConverter();
            // Save the pictures as files in a folder next to the Markdown file; Embed writes them in the text
            converter.ImageMode = WordToMarkdownImageMode.File;
            converter.ImagesFolder = SampleFiles.Output("word_images");
            converter.ImagesLinkPath = "word_images";

            // The Markdown text is written to a file encoded as UTF-8
            converter.ConvertToMarkdownFile(docx, SampleFiles.Output("word.md"));
            Console.WriteLine("output/word.md written");
        }
    }
}
