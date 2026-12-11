HtmlToMarkdown htmlToMarkdownConverter = new HtmlToMarkdown();

string markdown = await htmlToMarkdownConverter.ConvertUrlToMarkdownAsync("https://www.example.com", cancellationToken);
