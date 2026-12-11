# Set HTTP Request Cookies

The HiQPdf HTML to PDF and HTML to Image converters can be configured to transmit a set of HTTP cookies to the web server when requesting the web page to be converted. For example, the HTTP cookies to be transmitted to the web server are added to the HttpCookies collection of the HiQPdf.Next.HtmlToPdf object using the KeyValueCollection.Add(String, String) method, which takes the cookie name and cookie value as parameters. Adding custom HTTP cookies to a request can be useful for scenarios such as handling various types of authentication. Below is a simple code sample that demonstrates how to add cookies to a request.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/custom-http-cookies.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Set HTTP Request Cookies | 58 |
