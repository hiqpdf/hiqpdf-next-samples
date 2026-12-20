# Authentication Handling

The web page you want to convert might be protected by different types of authentication. The most common authentication methods are Integrated Windows Authentication, Forms Authentication and custom login pages. The HiQPdf HTML to PDF Converter offers support for resolving all these types of authentication.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/authentication-handling.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Code Sample - Explicitly Set the Authentication Options | 11 |
| `Sample2.cs` | Code Sample - Explicitly Set the Forms Authentication Cookie | 6 |

## Sample1.cs - Code Sample - Explicitly Set the Authentication Options

```csharp
// Create the HTML to PDF converter
HtmlToPdf htmlToPdfConverter = new HtmlToPdf();
// Set authentication options
htmlToPdfConverter.Authentication.Username = username;
htmlToPdfConverter.Authentication.Password = password;

// Create the HTML to Image converter
HtmlToImage htmlToImageConverter = new HtmlToImage();
// Set authentication options
htmlToImageConverter.Authentication.Username = username;
htmlToImageConverter.Authentication.Password = password;
```

## Sample2.cs - Code Sample - Explicitly Set the Forms Authentication Cookie

```csharp
HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

// Add the authentication cookie to the request
htmlToPdfConverter.HttpCookies.Add(AuthCookieName, AuthCookieValue);

htmlToPdfConverter.ConvertUrlToMemory(urlToConvert);
```
