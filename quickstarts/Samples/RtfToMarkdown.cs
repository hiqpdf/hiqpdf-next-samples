using HiQPdf.Next;

namespace HiQPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- RtfToMarkdown [arguments]
    public static class RtfToMarkdown
    {
        public static void Run(string[] args)
        {
            // Set the serial number from an environment variable; without it the library runs in demo mode.
            string? serialNumber = Environment.GetEnvironmentVariable("HIQPDF_SERIAL_NUMBER");
            if (!string.IsNullOrEmpty(serialNumber))
                Licensing.SerialNumber = serialNumber;

            string rtf = args.Length > 0 ? args[0] : SampleFiles.Input("RTF_Document.rtf");

            var converter = new RtfToMarkdownConverter();
            string markdown = converter.ConvertFileToMarkdown(rtf);
            File.WriteAllText(SampleFiles.Output("rtf.md"), markdown);
            Console.WriteLine($"output/rtf.md: {markdown.Length:N0} characters");
        }
    }
}
