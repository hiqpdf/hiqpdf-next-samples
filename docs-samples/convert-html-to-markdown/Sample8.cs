using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class HtmlToMarkdownController : Controller
    {
        public IActionResult Index()
        {
            var model = new HtmlToMarkdownViewModel();

            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertToMarkdown(HtmlToMarkdownViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            // create the HTML to Markdown converter
            HtmlToMarkdown htmlToMarkdownConverter = new HtmlToMarkdown();

            // set browser width
            htmlToMarkdownConverter.BrowserWidth = model.BrowserWidth;

            // write the links of the HTML document as Markdown links
            htmlToMarkdownConverter.IncludeLinks = model.IncludeLinks;

            // set how the images of the HTML document are written in Markdown
            htmlToMarkdownConverter.ImageMode = SelectedImageMode(model.ImageMode);

            // set wait time before starting conversion
            htmlToMarkdownConverter.WaitBeforeConvert = model.WaitTime;

            // set HTML Load timeout
            htmlToMarkdownConverter.HtmlLoadedTimeout = model.LoadHtmlTimeout;

            string markdown = null;
            if (model.UrlOrHtmlCode == "ConvertUrl")
            {
                // convert URL
                string url = model.Url;

                markdown = htmlToMarkdownConverter.ConvertUrlToMarkdown(url);
            }
            else
            {
                // convert HTML code
                string htmlCode = model.HtmlCode;
                string baseUrl = model.BaseUrl;

                markdown = htmlToMarkdownConverter.ConvertHtmlToMarkdown(htmlCode ?? string.Empty, baseUrl);
            }

            // send the Markdown file to browser
            FileResult fileResult = new FileContentResult(Encoding.UTF8.GetBytes(markdown), "text/markdown; charset=utf-8");
            fileResult.FileDownloadName = "HtmlToMarkdown.md";

            return fileResult;
        }

        private MarkdownImageMode SelectedImageMode(string selectedValue)
        {
            switch (selectedValue)
            {
                case "None":
                    return MarkdownImageMode.None;
                case "KeepSource":
                    return MarkdownImageMode.KeepSource;
                case "Embed":
                    return MarkdownImageMode.Embed;
                default:
                    return MarkdownImageMode.Link;
            }
        }
    }
}
