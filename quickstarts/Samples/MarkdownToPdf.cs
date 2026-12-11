using HiQPdf.Next;

namespace HiQPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- MarkdownToPdf [arguments]
    public static class MarkdownToPdf
    {
        public static void Run(string[] args)
        {
            // Set the serial number from an environment variable; without it the output is watermarked (demo mode).
            string? serialNumber = Environment.GetEnvironmentVariable("HIQPDF_SERIAL_NUMBER");
            if (!string.IsNullOrEmpty(serialNumber))
                Licensing.SerialNumber = serialNumber;

            string markdown = File.ReadAllText(args.Length > 0 ? args[0] : SampleFiles.Input("Markdown_Document.md"));
            var converter = new MarkdownToPdfConverter();
            byte[] pdf = converter.ConvertStringToPdf(markdown, "https://www.hiqpdf.com");
            File.WriteAllBytes(SampleFiles.Output("markdown.pdf"), pdf);
            Console.WriteLine("output/markdown.pdf written");
        }
    }
}
