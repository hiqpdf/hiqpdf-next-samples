# Set HTTP Request Headers

The HiQPdf HTML to PDF and HTML to Image converters can be configured to transmit a set of custom HTTP headers to the web server when requesting the web page to be converted. For example, the HTTP headers to be transmitted to the web server are added to the HttpHeaders collection of the HiQPdf.Next.HtmlToPdf object using the KeyValueCollection.Add(String, String) method, which takes the HTTP header name and HTTP header value as parameters.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/custom-http-headers.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Set HTTP Request Headers | 62 |
