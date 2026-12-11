HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

// Add the authentication cookie to the request
htmlToPdfConverter.HttpCookies.Add(AuthCookieName, AuthCookieValue);

htmlToPdfConverter.ConvertUrlToMemory(urlToConvert);
