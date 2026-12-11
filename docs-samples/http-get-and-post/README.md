# HTTP GET and POST Requests

When converting an HTML document from a given URL, the HTML converters access the document using the GET HTTP method by default. The HiQPdf HTML to PDF and HTML to Image converters can also be configured to access the web page using the POST HTTP method and to transmit a set of fields to the web server. For example, the HTTP POST fields to be transmitted to the web server are added to the HttpPostFields collection of the HiQPdf.Next.HtmlToPdf object using the KeyValueCollection.Add(String, String) method, which takes the field name and the field value as parameters. If the collection is not empty, the converter makes a POST request to the web page URL using the fields from this collection. If the POST fields collection is empty, the converter makes a default GET request.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/http-get-and-post.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | HTTP GET and POST Requests | 84 |
