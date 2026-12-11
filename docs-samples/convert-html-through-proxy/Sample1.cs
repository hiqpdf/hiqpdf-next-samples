using HiQPdf.Next;

public byte[] ConvertHtmlThroughProxy(string url, string proxyHostName, int proxyPortNumber,
    string proxyUsername, string proxyPassword, string[] excludedHosts)
{
    // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
    // Licensing.SerialNumber = "your-serial-number";

    // Create an HTML to PDF converter object with default settings
    HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

    // The protocol of the proxy used to load the HTML page and its resources. With the None protocol
    // the network settings of the system are used, as when no proxy is configured
    htmlToPdfConverter.Proxy.Protocol = ProxyProtocol.Http;

    // The address of the proxy server
    htmlToPdfConverter.Proxy.Host = proxyHostName;
    htmlToPdfConverter.Proxy.Port = proxyPortNumber;

    // The credentials for a proxy which requires authentication
    if (!string.IsNullOrEmpty(proxyUsername))
    {
        htmlToPdfConverter.Proxy.Username = proxyUsername;
        htmlToPdfConverter.Proxy.Password = proxyPassword;
    }

    // The hosts accessed directly, without the proxy: host names, IP addresses, domains with
    // their subdomains (*.example.com) or CIDR ranges (10.0.0.0/8). The local machine is
    // always accessed directly
    if (excludedHosts != null)
        htmlToPdfConverter.Proxy.ExcludedHosts = excludedHosts;

    // The same proxy options are available in the HTML to image converter

    // Convert the HTML page to a PDF document in a memory buffer
    byte[] outPdfBuffer = htmlToPdfConverter.ConvertUrlToMemory(url);

    return outPdfBuffer;
}
