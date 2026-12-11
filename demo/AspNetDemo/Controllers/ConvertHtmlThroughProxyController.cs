using System;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class ConvertHtmlThroughProxyController : Controller
    {
        public IActionResult Index()
        {
            var model = new ConvertHtmlThroughProxyViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertToPdf(ConvertHtmlThroughProxyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            // Create an HTML to PDF converter object with default settings
            HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

            // The protocol of the proxy used to load the HTML page and its resources. With the None protocol
            // the network settings of the system are used, as when no proxy is configured
            htmlToPdfConverter.Proxy.Protocol = SelectedProxyProtocol(model.ProxyType);

            if (htmlToPdfConverter.Proxy.Protocol != ProxyProtocol.None)
            {
                // The address of the proxy server
                htmlToPdfConverter.Proxy.Host = model.ProxyHostName?.Trim();
                htmlToPdfConverter.Proxy.Port = model.ProxyPortNumber;

                // The credentials for a proxy which requires authentication
                if (!string.IsNullOrEmpty(model.ProxyUsername))
                {
                    htmlToPdfConverter.Proxy.Username = model.ProxyUsername;
                    htmlToPdfConverter.Proxy.Password = model.ProxyPassword;
                }

                // The hosts accessed directly, without the proxy: host names, IP addresses, domains with
                // their subdomains (*.example.com) or CIDR ranges (10.0.0.0/8). The local machine is
                // always accessed directly
                if (!string.IsNullOrWhiteSpace(model.BypassedHosts))
                {
                    htmlToPdfConverter.Proxy.ExcludedHosts = model.BypassedHosts
                        .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(host => host.Trim())
                        .ToArray();
                }
            }

            // The same proxy options are available in the HTML to image converter

            // Convert the HTML page to a PDF document in a memory buffer
            byte[] pdfBuffer = htmlToPdfConverter.ConvertUrlToMemory(model.Url);

            // Send the PDF file to browser
            FileResult fileResult = new FileContentResult(pdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "HtmlThroughProxy.pdf";

            return fileResult;
        }

        private ProxyProtocol SelectedProxyProtocol(string selectedValue)
        {
            switch (selectedValue)
            {
                case "Http":
                    return ProxyProtocol.Http;
                case "Socks5":
                    return ProxyProtocol.Socks5;
                default:
                    return ProxyProtocol.None;
            }
        }
    }
}
