using HiQPdf.Next;

namespace HiQPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- HtmlToMarkdown [arguments]
    public static class HtmlToMarkdown_Quickstart
    {
        public static void Run(string[] args)
        {
            // Set the serial number from an environment variable; without it the library runs in demo mode.
            string? serialNumber = Environment.GetEnvironmentVariable("HIQPDF_SERIAL_NUMBER");
            if (!string.IsNullOrEmpty(serialNumber))
                Licensing.SerialNumber = serialNumber;

            string url = args.Length > 0 ? args[0] : "https://www.hiqpdf.com";

            var converter = new HtmlToMarkdown();
            // The images are written with their alternative text and URL by default; None, KeepSource and Embed are the other modes
            converter.ImageMode = MarkdownImageMode.Link;
            string markdown = converter.ConvertUrlToMarkdown(url);
            File.WriteAllText(SampleFiles.Output("url.md"), markdown);
            Console.WriteLine($"output/url.md: {markdown.Length:N0} characters");

            // Converter instances are not reusable: create a new one for every conversion.
            // HTML string; the base URL resolves the relative links and images
            converter = new HtmlToMarkdown();
            // Convert only the article and leave its navigation out
            converter.ConvertedElementsSelector = "article";
            converter.ExcludedElementsSelector = "nav";
            string html = "<html><body><nav>Home</nav><article><h1>Hello from HiQPdf Next</h1><nav>Section links</nav>"
                + "<p>A paragraph with a <a href=\"/hiqpdf-next-dotnet\">link</a>.</p><ul><li>First item</li><li>Second item</li></ul>"
                + "<table><tr><th>Name</th><th>Value</th></tr><tr><td>Pages</td><td>12</td></tr></table></article></body></html>";
            markdown = converter.ConvertHtmlToMarkdown(html, "https://www.hiqpdf.com");
            File.WriteAllText(SampleFiles.Output("string.md"), markdown);
            Console.WriteLine($"output/string.md: {markdown.Length:N0} characters");
        }
    }
}
