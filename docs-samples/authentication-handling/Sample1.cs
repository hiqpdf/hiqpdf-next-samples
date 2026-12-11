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
