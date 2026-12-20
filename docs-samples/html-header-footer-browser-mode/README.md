# Add HTML in Header and Footer Using Browser Mode

HiQPdf HTML to PDF Converter allows you to include any valid HTML markup and elements in the header and footer. You can use the special CSS class names such as pageNumber and totalPages to insert dynamic page numbering. This provides a fast and efficient way to add HTML headers and footers with minimal overhead. For more advanced options and layout control, you can use the custom header and footer implementation.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/html-header-footer-browser-mode.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Code Sample - Add HTML in Header and Footer Using Browser Mode | 87 |
| `Sample2.html` | Header HTML Template | 25 |
| `Sample3.html` | Footer HTML Template | 25 |

## Sample1.cs - Code Sample - Add HTML in Header and Footer Using Browser Mode

```csharp
using System.IO;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class PdfHeadersAndFootersBrowserModeController : Controller
    {
        IWebHostEnvironment m_hostingEnvironment;
        public PdfHeadersAndFootersBrowserModeController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        // GET: PdfHeadersAndFooters
        public ActionResult Index()
        {
            var model = SetViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertToPdf(PdfHeadersAndFootersBrowserModeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            // create the HTML to PDF converter
            HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

            // enable the header and footer display in the generated PDF document
            htmlToPdfConverter.Document.DisplayHeaderFooter = model.DisplayHeaderFooter;

            if (htmlToPdfConverter.Document.DisplayHeaderFooter)
            {
                if (model.HeaderEnabled)
                {
                    // create space for header content
                    if (model.HeaderHeight.HasValue)
                        htmlToPdfConverter.Document.Margins.Top = model.HeaderHeight.Value;

                    // set header template
                    string headerTemplateHtml = model.HeaderHtml;
                    htmlToPdfConverter.Document.HeaderTemplate = headerTemplateHtml;
                }

                if (model.FooterEnabled)
                {
                    // create space for the footer content
                    if (model.FooterHeight.HasValue)
                        htmlToPdfConverter.Document.Margins.Bottom = model.FooterHeight.Value;

                    string footerTemplateHtml = model.FooterHtml;
                    htmlToPdfConverter.Document.FooterTemplate = footerTemplateHtml;
                }
            }

            byte[] pdfBuffer = htmlToPdfConverter.ConvertUrlToMemory(model.Url);

            FileResult fileResult = new FileContentResult(pdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "PdfHeadersAndFooters.pdf";

            return fileResult;
        }

        private PdfHeadersAndFootersBrowserModeViewModel SetViewModel()
        {
            var model = new PdfHeadersAndFootersBrowserModeViewModel();

            var contentRootPath = Path.Combine(m_hostingEnvironment.ContentRootPath, "wwwroot");
            model.HeaderHtml = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoFiles/Html/HeaderTemplate.html"));
            model.FooterHtml = System.IO.File.ReadAllText(Path.Combine(contentRootPath, "DemoFiles/Html/FooterTemplate.html"));

            return model;
        }
    }
}
```

## Sample2.html - Header HTML Template

```html
<!DOCTYPE html>
<html>
<head>
    <title>Header HTML Template</title>
    <link href="styles/webfonts.css" type="text/css" rel="stylesheet">
</head>
<body style="font-family: Verdana, sans-serif; font-size: 14px">
    <table style="width: 100%">
        <tr>
            <td style=" font-size:16px; font-weight: bold; color: navy">Header HTML with Page Numbers</td>
            <td rowspan="2">
                <a href="http://www.hiqpdf.com">
                    <img style="float: right; height: 40px" src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAGQAAABkCAYAAABw4pVUAAAAGXRFWHRTb2Z0d2FyZQBBZG9iZSBJbWFnZVJlYWR5ccllPAAAA9lpVFh0WE1MOmNvbS5hZG9iZS54bXAAAAAAADw/eHBhY2tldCBiZWdpbj0i77u/IiBpZD0iVzVNME1wQ2VoaUh6cmVTek5UY3prYzlkIj8+IDx4OnhtcG1ldGEgeG1sbnM6eD0iYWRvYmU6bnM6bWV0YS8iIHg6eG1wdGs9IkFkb2JlIFhNUCBDb3JlIDUuMC1jMDYxIDY0LjE0MDk0OSwgMjAxMC8xMi8wNy0xMDo1NzowMSAgICAgICAgIj4gPHJkZjpSREYgeG1sbnM6cmRmPSJodHRwOi8vd3d3LnczLm9yZy8xOTk5LzAyLzIyLXJkZi1zeW50YXgtbnMjIj4gPHJkZjpEZXNjcmlwdGlvbiByZGY6YWJvdXQ9IiIgeG1sbnM6eG1wUmlnaHRzPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvcmlnaHRzLyIgeG1sbnM6eG1wTU09Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9tbS8iIHhtbG5zOnN0UmVmPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvc1R5cGUvUmVzb3VyY2VSZWYjIiB4bWxuczp4bXA9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC8iIHhtcFJpZ2h0czpNYXJrZWQ9IkZhbHNlIiB4bXBNTTpPcmlnaW5hbERvY3VtZW50SUQ9ImFkb2JlOmRvY2lkOnBob3Rvc2hvcDo5ZDVmYWVjNy0yNzhlLTExZDgtODNjZS1kYTFkYzFmMGFlNTQiIHhtcE1NOkRvY3VtZW50SUQ9InhtcC5kaWQ6NzBENzYwQjIxQ0E0MTFFMUI1MUJCQTc5RkJCM0VGNTYiIHhtcE1NOkluc3RhbmNlSUQ9InhtcC5paWQ6NzBENzYwQjExQ0E0MTFFMUI1MUJCQTc5RkJCM0VGNTYiIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENTNS4xIFdpbmRvd3MiPiA8eG1wTU06RGVyaXZlZEZyb20gc3RSZWY6aW5zdGFuY2VJRD0ieG1wLmlpZDpBOUU0QzY2NjJBMDNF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" />
                </a>
            </td>
            <td rowspan="2" style="width: 5px"></td>
        </tr>
        <tr>
            <td>
                <span style="font-size: 14px">Page <span style="color:blue" class="pageNumber"></span> of <span style="color:green" class="totalPages"></span> pages</span>
            </td>
        </tr>
    </table>
</body>
</html>
```

## Sample3.html - Footer HTML Template

```html
<!DOCTYPE html>
<html>
<head>
    <title>Footer HTML Template</title>
    <link href="styles/webfonts.css" type="text/css" rel="stylesheet">
</head>
<body style="font-family: Verdana, sans-serif; font-size: 14px">
    <table style="width: 100%">
        <tr>
            <td style=" font-size:16px; font-weight: bold; color: navy"><span class="url"></span></td>
            <td rowspan="2">
                <a href="http://www.hiqpdf.com">
                    <img style="float: right; height: 40px" src="data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAGQAAABkCAYAAABw4pVUAAAAGXRFWHRTb2Z0d2FyZQBBZG9iZSBJbWFnZVJlYWR5ccllPAAAA9lpVFh0WE1MOmNvbS5hZG9iZS54bXAAAAAAADw/eHBhY2tldCBiZWdpbj0i77u/IiBpZD0iVzVNME1wQ2VoaUh6cmVTek5UY3prYzlkIj8+IDx4OnhtcG1ldGEgeG1sbnM6eD0iYWRvYmU6bnM6bWV0YS8iIHg6eG1wdGs9IkFkb2JlIFhNUCBDb3JlIDUuMC1jMDYxIDY0LjE0MDk0OSwgMjAxMC8xMi8wNy0xMDo1NzowMSAgICAgICAgIj4gPHJkZjpSREYgeG1sbnM6cmRmPSJodHRwOi8vd3d3LnczLm9yZy8xOTk5LzAyLzIyLXJkZi1zeW50YXgtbnMjIj4gPHJkZjpEZXNjcmlwdGlvbiByZGY6YWJvdXQ9IiIgeG1sbnM6eG1wUmlnaHRzPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvcmlnaHRzLyIgeG1sbnM6eG1wTU09Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9tbS8iIHhtbG5zOnN0UmVmPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvc1R5cGUvUmVzb3VyY2VSZWYjIiB4bWxuczp4bXA9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC8iIHhtcFJpZ2h0czpNYXJrZWQ9IkZhbHNlIiB4bXBNTTpPcmlnaW5hbERvY3VtZW50SUQ9ImFkb2JlOmRvY2lkOnBob3Rvc2hvcDo5ZDVmYWVjNy0yNzhlLTExZDgtODNjZS1kYTFkYzFmMGFlNTQiIHhtcE1NOkRvY3VtZW50SUQ9InhtcC5kaWQ6NzBENzYwQjIxQ0E0MTFFMUI1MUJCQTc5RkJCM0VGNTYiIHhtcE1NOkluc3RhbmNlSUQ9InhtcC5paWQ6NzBENzYwQjExQ0E0MTFFMUI1MUJCQTc5RkJCM0VGNTYiIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENTNS4xIFdpbmRvd3MiPiA8eG1wTU06RGVyaXZlZEZyb20gc3RSZWY6aW5zdGFuY2VJRD0ieG1wLmlpZDpBOUU0QzY2NjJBMDNFMTExQkU5NkM3QjBBNDQ3QzdDRSIgc3RSZWY6ZG9jdW1lbnRJRD0iYWRvYmU6ZG9jaWQ6cGhvdG9zaG9wOjlkNWZhZWM3LTI3OGUtMTFkOC04M2NlLWRhMWRjMWYwYWU1NCIvPiA8L3JkZjpEZXNjcmlwdGlvbj4gPC9yZGY6UkRGPiA8L3g6eG1wbWV0YT4gPD94cGFja2V0IGVuZD0iciI/Pp58gpIAABjYSURBVHja7J0JWFNX2sdvbjYSQiCENazKKiiCSgWlYqHjrkjtqEVba0erM05bP61tv+nmVFvbTu1Mp1atS0tbl7pr1aq4IYuiZXEDVFT2PWFJyHpzk+89IVBE0ITcAPbj+NyH5ArJzfmd9/8u55wbml6vxwZa/2n4QBcMABloA0AGgAy0ASADQAbaAJDuG0GQf4jPwXhSL1yh0mB1Eqmw8G5VaFVt47h7ZXVDk2ZErxwa6Fk5AKQXWotchdU1yAQlleKht+9VjalvkD0taWwJJ3U6DxqNZvidQyk5xCAv5xdtOewnFgitv2bqWi2JQafzq+qawvKLKqKLSmrHyRXqCJWa8GAwcIyOw0HHH7Ka8U8FPzd76uhDA0AoaJU1jfYVtQ0hJRXimLultWObZYpRAMEDx2kYg0HHcBqOGY2hy4Y+C6ElS5e88MzI0ABPCTqn0+lpag2h59iwBiTrkRZA6rAmqZx/+351SHl1w5iyKsm4WnFzuIYgfXQ6HcZkMjAEwpyORNIF/3wOnc79JGiQaAmyJIBE27ondR1IWerk2OEnGXR8wEJQA63Ha+ub7avrm4NAgkbD49haiXQESJAP9KJBghh0+iMtwNSm1mj1U58ZPm3SuLBf0fOPN/6SXVohHhnsL9oWHx2yZvgQ77L/9xYCDpj17+9PJcvkyhlMRuvoR6PVhs2k/L3oOI2Wc6NkcRsQgK3mclhYSUX9om17U6dFRwR8GhcdstnN2V79h85D5Eo1JoNoqKvmIuSr5kwd/RYAKEIgmAw6RqPCHLppTCZd1+GpQfdYIINsFtMtM+fOf/793cnU1KzCOLCmP6aFIBjrt51I1mi1Xj7uThlBg91z7Pmc/MFeLmUAgUAARg0bdBssY+qPhzJPkqRuMN26et5x9D9ghsgvgfOP2nviytmsq/eSEyeM/Aiut/gPBeSX07nPQ6K2AEYmdv12Wdy1WwaZlgv4tmUQHOXMmhj5EWh30YhQ3yI4P+PHQxknwK94Id9hreS9XQZotId0EUkmF8BU1ze9vHHH2akBg9w+mxEfsdFbJFQ+8ZJVXi2xu3z93jqQA4NzRj+Rb4DDVq5UDWmWKucnH0w/dq2wzAf9PkDJfykxJgECilqwFKsCaZIqaFK5koEAdCltYLkwiJxv3av64psdZy4cOPXbRGTtTywQFL7uPX7lbYj3/btyCTgAQlaD6bHA5APpRwGKhxFKHoJCw2kSnXUiPQMQsFp6k0xBxx9jiWgAEQQZeTaz4OR/k1N+upR31++JBJKbXxxyv7zuf5DDfGTk0+ovhgGUIwDF1Qjl8jNRQ2bJlZomawEBy2CAZNFN6gwkYxCN1Yib5+84nHl5+94L70Bkxn1igIAcYIdTcj9jsRgmXbQRykiQr4MAxRE9mRI7/ELMCP/ZCqWmxUo+hGHu50QyBo5fmFdQuu6/P5xOP5F6fWp30WO/AnIuq/C55hbFNHMcswGKHhvzw4H0A+D47dDzeQljT0dF+CUBFCo/dVs8SzceZjckYyDDI46dzzu2fvuJ3VcLywL7LZC7pbX81KyCTzls82tECAJ4jfHf70/bV1xez0VSMT9h7NGoCP/5ChU1iQEECx0thN7T10G5EgqTQQ3mbvs59TI4/veq65t5/QoIxPDYybTrb4IvDuhxNg1QIBCYuO/ElV0gBzYIyoszxxyICvdfCJZi0WwTvC4mchVoeipZXeYHqKpgw3S4fa96zb+2HM9MSb8xut8AuZx3Lzi/qHIFm2VZGoMCgbIqScLmXeeSAQoTjcb5CWN2REf4LQEoPQ69IL/BvNwdDZYGg4ZuiYU8dM3wmZUqTRip0wf1CyCNzXLszKX8zyHXsKXiApBOl1aK5wCUbdIWJY4sZd7MsdtBvl5D8xt9LVndOH3CScC73C+AnEq/kVgnbp5OZRm7FUr9S9/uPrdJ1qJEmTWSr2+iwv3eBEvp9SjrUQ1Vx2EwFgf4upb2OZD6Bhkv+2bJp9aY7LGB4KC0UvLq5t3nvkIhZqt8jV0PlvJeDy2FsDTK6s4/2dtx8pkMhqpPgaCRsf/ElVUaNRForSptq6VIXt+08+znBktB0dfMMR8/FTb4Y6WasMRCKAOCKhMiN8FvtlzrzNubDASceBAcK1ks606hICjg6Fdt3n1+rbhRxkLyNWti5HtODrz1GkLb55JFwDUED3LP6dOwt0Whxg6c/O0zBoNui/VC4wCUopKat4tKat3RczueDbY0Ke5NB77tBlOgGGdB9VRLlgqs1M/H9cDQIM+MtvC/oaml94FkZt9JqJNIE3prPloNnT4syGvDiFDfdsfp7uKA/XVe/GsAZXtXUJC2ow4ySls9HFVUShaC4ePhtAMGRhKfx1Gg94PEdvbBlOylVH72x+pPRU0DDyKrT60x1drd6AaZqpr57IhPOuc57s722N/mxb+6cedZGwi/56HkEi0XgqZw4HPzBfa26WFBXueH+IuyBXzbmg4WQgWM7UuS4l61s7XRoWvccSRz5m/Xi3cFDHJNJQhys6GibW0gqCyekn5zBYzI4N4CgqZUw0N81nqJhPVd/b+bs73ur0lxC7fuSVVBaGEXEuhxPMTfIwss6I6DHbdHg84EGBvAMl4HGHrUJzsPZ87NyruXzLfj0Ktqm4aUV0vsB3u7NFsdSO7NksDsm8WruL20pglNVtnzubmzJo7a/qjfg84n3lk6bRFyFY+rFoC1MSyE8QXAWAUwDAN0x+HMhQBjC5fT+sYajVZUXFEfBkDSrQqkoVnOPHo272voJJ7K/JDz9w4xrC6hd/Cxj+6ACTFD/xek57GJx+PmX9qaUq2h9xyGcM2SF575AMHQt8JYCjA2oTmT9g5k4CgAiYkfE2pdIHViKQ6j4+sgP/fN0JdIrzoeLBOeo9dmSZpamFV1jRAP4Ezjubbjgec6nY7t5Gh3ceyowBQqre7mnQomcsBmwVABDE/hu0tfiP8ERXjo73ccubgCYKzvCMPgoMCPQcDztFypXkfFmuJugQT7uavhOEaNXyAMmTeSGJLsspCLoyIgOEbC1JFvepCAmaW3cgjxB3s7r1iaFP9vg0y1wvhHVt7djzvDMADBcUzc1BIBUBwHeTo3WD3Kqqxp5ObfrQwCLdaigh3ot1bk6oB6Fa1OII2HrtPP9sfwdyQNp5HQMXoUNkPI2GX8YDwob6D7HFOjOxROx4wK/Ov0+IjNCAZa7AD51xqwjPe6gtHB97nduV8zDIBcsBoQVMI+f6kw9sSF618oVZpRqFqCOpXFpOuYTAbqcK3xIDv97PIcXDQJkpTx1uKpK5Du9lYDp18LYWkLSAsPTc12Y0Uof9FOjg1bPD0uIhmdq65rwrb8fP4LcYNs5aNgGAMHrLym4WmAfwG3sKzUJZDSKon94ZTsD27fr3nDxoZJ73BBNLh2Oug93egnTG9wnTX1zf4QIq4Z5OXc2FtAoIMveLoKos5fLny/vKphDgrfOy4JQpYBDlw9JTbspWlxEXuNMGibdp39urFZsYxtQriPgpayKnEMyokslVz8wToNicrrkzf8mJJZVFK7AkDQOxNHzwyrzM080OsASEFppTgC68WGwuKoCP/85QsnzY0fEzIJLDwL+TS90TIAhnxy7PA57TDqm+ibdp7d1iQFGCbW7ZBjb5YpR5RVih0pK53USqSsz7ce/+rYuau/kqQ+1FqJIMTscVgfNFQfmzUp8tSbi6fEjho2eKlaTVSCj2gBGM9Piws/YrQMNsD4sUmmeMXckQ6S7FxWLQmnzofoMV1js/xZGEFWWwSNPmRxhXi8QqmhgfX1yU4hJ4GdZsFzMd+OHOp7vFbc7AT5w1UjDM6mXed2gmUk9kR2UJfdLa2LiYsOPUeJhbg68bUeroKTWq3VlnYatLuxqSX8bmmtJ9bHbWigZ0UbDPBtfPAZ+5uk8sSe+gC0w6sCHLuly1Af8CH+vq7pWtK624shULMtq5LEYP2kgc8QbNx59hBYxhRLHDJaqiqTq8LB6oSUAfFyF/4Go1hmzQ5Acnj7fnVsf4BRWdvounnnuaNgGXGWRkdI5NVqrVNxuWVBywNAAnxdqwT2vBsoB7FGQ9OfECKWhgR4bO1rGKmXb3l+9f2p4+DAx1JVHUD51Z2SmhjKgNhy2Hpvd8eLxjkGamHAa0JiVrQ0KW4yJGA5fQxj0P4TV34ltOTI7pLFnrQOdS1qgKDm5+OaRvXuAGPCdGPxnPGTgga7F/YpjKzC4AMnrpxksRjDqN7BhepaksaW4fUSmQtlQLxFwhy4UBmllsFk5C6aM35K4CC3+30JIyP7jt++k7+dZLIYgbiVQnuSJIW3i6vDqQRS5cDnXqdiZ5MRxqXFc8dPBRgVfe036HSaPaTnPrgVN5ui0L68WjKup5uQ8IfrMjjmIxJmWhr+GmSKxUgFmZoW6OtW0x+iqmFBXtcdHXj5Op31ci1DXatSMranfhjvKiyF8DfNkhsKGC3j5KLZ4xPAMhqwftJ4XBstZOppVtzX2FrXalGGl1SI3SgBglrgIPdcOk7v0TYzohXGEbCMWQBDatTueHR7i/vl9c59DcXfx+UcYUUgqCmVGgfI2sMsq2V1aM6OdtVCR96Nxib50+ZEImiCh8th737l+XELAYbaCGPCnuOX94JM2BcUVc4NDfBYlzhh1PdCAY/oCyCDvVwusRh0FLTYUf3aaHZRrdEqhgV7fT7ET3SZMiBo/sNVyE8XS2QmA1GqNNgQf1Fy0vToRaDTJCrlH0+9NiM1q2AnxPo8HGeguQffvIKyb0sqxQuiIwJWj3sq6DSamevN5u7iUMmxYeVBx43rbqt0TxpavsSxYaZPixu1Ii46JJuyKKuDbGWY6tgRjGA/0SbwGX9pg/Hd/rQ/n0y7tpdORzBo7f4JLhpNjY45fv5qypfbT+y+cbs8uDeBQASJeXs4pcmVKkMnmnMgBUC+teOBqg/w+ZtBEVYtXzgx3hIY3VoIar6ezjk2bFYjuHYB7fEwvgSfsdKw11uLYFxYcP1W+VZwoszuEihkhZDVzj2dmc+F6CehN6HERgYlQ+AhhWTVnFU0TADCLKuSdFwpw7C345QnxI/4ICLUp4CKaYtugbg42dWBnFyTypXju9tla4TxCcB4tx3GvguvXiss3wwd/tirQ3LIZjF6/e6VIQEe9+D4V0/+ViL9fVsIyjXQIkJbNnXll26B2Nqw0T69jGu3ysbTWXh3MN4HGGtb74KgBctIf/3arfKvHrcooHMsYK2OV10770NKxd40nI4CDLTYgsB+X4hheKwntQRr8HAtXeDatvKl7UBxP2n8aThHw2g6Yee+0BGYTq4zzAfT2FyMxmRbB4ixrpV+tbCsOxhvAoz1v8tU2tsgU5/2YNmpVYBoiq9zxV++8oueJMIwGl3fqaN/f6zX6eh2jjoam6PtAprJ5/QkqaU7uBCsQcMI4/8Rxs9GdDoeOKdTyfWcYbGp3KefL3osEG93xzzI3FFi59gJxjKAsbEdxt4Lq8EyPjTTMtpTF2sAkZ3YuhScbhhu62CIJ7BH7BPRawlMT1h4wxnwH0RlM6YpvWn636DAQKtp4YTHDzfJQiAaqbfnc6/KZMo4GvgRhVJNhgSIlgCM7QgGijq+35/22bXb5W/1EIZJQGrFUpu7pbXekMPcQVHSY6O+3NPuypxT7+A2Ju4vMvhIyyu/II0gWab2Aw2krgmzjZ27kjtm5n2TgLTWtZwycvKL4xh0uiYq3O/lOdOidiMYKjVB++Fgxn9Apl63cHX8Q5LVLFOgRQd+BXerRsPPOMhbxjY2y32jwv3fXTQn9stHDjoY6dKDX76LkaQzxujHdyIlCYzu6HaRP+Pv35nsQ1AY5+kquJSZe0c5b0bkfIixD6LzxRX1tJ8OZW6pb5AtomBHrsFCIOfBL1y+NR581gTo/HFNUsVQlE2jHAZNIiHLuHardP2hlBx54oSR33ZrHVeOhWlKCxbhXLv+CwOtUVNKtfaJy1cxRf5ak4EYEkQ/97y5U6MmAYw0A4zyepstP5/f0qJUv8imZgMo0Sqneu7pjJv74HUdWQxGlzfHZDGZ2JnMmxtRAAVQfnho0EkqsaY9n32Ms/v3ra31aiXGDnzqO94z8y6aFWWh5iMS1vp6ONUawkg1ge06eunrFgVlMNqBlFc10CFA0LOZjG7XhaHTYJH46cyb2+CxZuafRu5+0JFvm0U21kzDuXysXwPRamr5M5ev7sqK8cdb1++dI26UOYCDTWBTuzXaAKSxWcFAfsmUbJcDF5CScTP50OmcxI4Ri+Zu7tR2cv206ZQt4MjnrLYJi602q5bVVauTyPzgkwspvsb2O78BDJOuB/U3l81incm4ufNQSvbktpOOr65/m+nul6bXqPopDRLDObws/vRl27obNGYBuVdWF0GSOqr3ErRFWUzMnB2zrfLFOZ2ZvxccvWG9MEPkXy9cvuU5Gp15BUUx/c93KEj7WStXMVx9tWZXex9ymFodAKkdReWymU55CMOYwJnVAAoPgoH9h1NyDOuhmKIAiUPSewmg01fRiOw3MCAcZ3oEJtuOn5vxyJTI5GGsJWlKpWYE1QuxO91GyWzro7VCEYCjPwA+JdJQh3smqcbhpbUzoBPy+wcUPfJxdQ4vffQBjfXoDV0md8D98jqnWnFzCJWTOmiGLcDXzeJ7khijLxewlMO/nMk1lCF4cfPKBQsMUIr6GopepcA4I/70T/aQ6KrHFg1MfVE/b5empyODXyZ1+gJLtkk/WMrRo+liym4SA7mL6MzFgqO37lcHGy3lPkCZrteoS/sMCvgy3M7xisP8D01aPoub8WGJeQnR+5cvnBgdEerzkVKlkREULDkFydJSBQStt6LjNK/v9l04eqe4xs8I5bZgwZrpYClVfQEFBgPJe3bBKrrAjaAUSFuDJFH6lz/HfvhiYkyUm7PDAXTHN3P3gXfj1JlUVPjQpJdGo/Xftif1lzslNYZbm9vGzbthkC+Nuq43oaCMnOkb+iN/xrI0kwdVT98sKtyv4I2XJzz/7NjQRCaTfgPJWA+xUGYh7eUHiAQ1hDZk68+pR8BS3I2WkiN4eW0i5CgNvQIFrWvD6WLIyN+Hn5jVgaCGqrzPTRx1+O/znx07xF/0gVZLNvdAxrSmlnHMhUIQ2uFgKQiKkxHKRbCU50G+pNaFQsN0CinGjZz8EThzs77Gj5IR6SUSypbNf3bNvBljRjs68PYgazFDxjpKFkY1FLCUyK17Ug8VFdc4GOXrPECZrdeRSkxvpQVzhtK6ezY/4bXNZvtBKq/jqeGDb7+zZNrc+DGh02k47aqJ315jFQvpBCVmy57U/WApdkZLOcWLnZuka2mk/nspUGldIdPZTVy4iiHyJ/oUCGqo8Jg4YeSxVYumxICM/QOspUH76KWbhDWBGEyvVb7QctbdAMWQmdnPfucwJ3LKyzpFM6XfeWQorQdF/gSWmNqjSNFaneDmbC//27z4dYvnjh8t4HN3orn4bhZwa60NpINPmbp1b+oOgMKi2XAx4bJvfuaOmLhIJ5dSpl16LQGO/I33cU7PpgCsftOR4cHed1cumjx/elzEZOCR3UVS2XbC6mtKkaWoVMRz3+1LOyhubHGgsWwwx2UbfuCMnPA3ndzyG8Kh0jovdvZam7Dx5T3OpXojHudxbbBJsWEnIUweB0nlW2At4g7RmMFCSJ2uDm0ToHomw7DcE94L3U4D3ZCZY8MsAVnVlVbWG3IUBEW4bMO3AGU5yJcFNEgM5/Jy7aYv22zJfEyvftOnj4eTEpLKf4UGeBw4n1X4zzv3q5PaojF0ayOQuV0NzfIkSyrKSBXRmmS0KQc9tmEzi0WugjxXJ/sL8L6X4fENF0c7BaPDe7RC+eYryTd/t1HmpHyK25ovN3qVQu/w4uo3Ga6+FgUKffZduCjDP3ImN36In+hWeIi3IVa/Vljmvn1fWi4AcTN1kKHrJ9EtYgmtYfM+i0kvdRHyc7xFwgwvd+HFoMHuBeDDZAwTIKOJrYZvln2oyElZjdvamw4DldZdfX9yWf3LSzQ2B3sigXTXdhy5OD8r7+5P3d38xgAApA3tpUfWZctlV/B53OwAH5dMH0/nDE83QYGnm6O0xxZGqDDJhmXrwFLeMcx5P3YSU4/qVQ3Ob/0UwR4SbfFXuvY7IOgu2l9sPX6wSaZMbLtxMwKAZMgoQRVgAXlurRKU5e4quA4SZJIFmF4QBCibXl+rvpkxX69ResEb4xCmARtQeDqjU5grxzgjJ60UvrbpS0rSmP74ferXb5X7btp5Ng/HaQ4ApVxgz7sWNNgt3UskzAwa5J4PEtTEoH7mspOTBitsqLZXFWT6EmWFEZp7eeGkVBxJNtT4gQN3hUzfsFIR5wmuuq75NYru6Kb+wwJBLSP7zrhGqZw1LNArByyi0YKlqtRVRJrqAFKVq+beVX9tXdkodX7GCE7k1O/5iW+kUvUe/RbIE9FI7UMSNgDkD9bwgS4YADLQBoAMABloA0AGgAw0K7T/E2AAV0q21FZLkGQAAAAASUVORK5CYII=" />
                </a>
            </td>
            <td rowspan="2" style="width: 5px"></td>
        </tr>
        <tr>
            <td>
                <span style="font-size: 14px">Page <span style="color:blue" class="pageNumber"></span> of <span style="color:green" class="totalPages"></span> pages</span>
            </td>
        </tr>
    </table>
</body>
</html>
```
