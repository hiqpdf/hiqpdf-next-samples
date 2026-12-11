// Create a HTML to Markdown converter object with default settings
HtmlToMarkdown htmlToMarkdownConverter = new HtmlToMarkdown();

// Convert the web page to a Markdown string
string markdown = htmlToMarkdownConverter.ConvertUrlToMarkdown("https://www.example.com");
