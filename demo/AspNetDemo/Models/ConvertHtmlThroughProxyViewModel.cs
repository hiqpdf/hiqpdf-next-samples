namespace HiQPdf_Next_AspNetDemo.Models
{
    public class ConvertHtmlThroughProxyViewModel
    {
        public string Url { get; set; } = "http://www.hiqpdf.com";

        public string ProxyType { get; set; } = "None";
        public string ProxyHostName { get; set; } = "proxy.example.com";
        public int ProxyPortNumber { get; set; } = 8080;
        public string ProxyUsername { get; set; } = string.Empty;
        public string ProxyPassword { get; set; } = string.Empty;
        public string BypassedHosts { get; set; } = "localhost, *.intranet.example.com, 10.0.0.0/8";
    }
}
