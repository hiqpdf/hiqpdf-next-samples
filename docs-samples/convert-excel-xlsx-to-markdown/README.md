# Convert Excel XLSX to Markdown

The Excel to Markdown Converter writes the content of Excel XLSX workbooks as Markdown text. The cells of each worksheet are written as Markdown tables, with the values shown as they are displayed in Excel.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/convert-excel-xlsx-to-markdown.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Convert an Excel Workbook to Markdown | 5 |
| `Sample2.cs` | Convert an Excel Workbook to Markdown | 4 |
| `Sample3.cs` | Pictures of the Worksheets | 1 |
| `Sample4.cs` | Pictures of the Worksheets | 8 |
| `Sample5.cs` | Worksheets to Convert | 2 |
| `Sample6.cs` | Values of the Formulas | 1 |
| `Sample7.cs` | Open Password Protected Workbooks | 1 |
| `Sample8.cs` | Asynchronous Methods | 1 |
| `Sample9.cs` | Code Sample - Convert Excel XLSX to Markdown | 139 |

## Sample1.cs - Convert an Excel Workbook to Markdown

```csharp
// Create an Excel to Markdown converter instance
ExcelToMarkdownConverter excelToMarkdownConverter = new ExcelToMarkdownConverter();

// Convert the Excel file to a Markdown string
string markdown = excelToMarkdownConverter.ConvertToMarkdown("workbook.xlsx");
```

## Sample2.cs - Convert an Excel Workbook to Markdown

```csharp
ExcelToMarkdownConverter excelToMarkdownConverter = new ExcelToMarkdownConverter();

// Convert the Excel workbook and write the Markdown text to a file encoded as UTF-8
excelToMarkdownConverter.ConvertToMarkdownFile(excelBytes, "workbook.md");
```

## Sample3.cs - Pictures of the Worksheets

```csharp
excelToMarkdownConverter.ImageMode = ExcelToMarkdownImageMode.Embed;
```

## Sample4.cs - Pictures of the Worksheets

```csharp
excelToMarkdownConverter.ImageMode = ExcelToMarkdownImageMode.File;

// The folder where the image files are saved
excelToMarkdownConverter.ImagesFolder = "output/workbook_images";

// Optionally set the path used by the links of the Markdown text and the name of the files
excelToMarkdownConverter.ImagesLinkPath = "workbook_images";
excelToMarkdownConverter.ImageFileName = "picture";
```

## Sample5.cs - Worksheets to Convert

```csharp
excelToMarkdownConverter.ConvertOnlyFirstWorksheet = true;
excelToMarkdownConverter.DisplayWorksheetTitle = false;
```

## Sample6.cs - Values of the Formulas

```csharp
excelToMarkdownConverter.RecalculateFormulas = true;
```

## Sample7.cs - Open Password Protected Workbooks

```csharp
excelToMarkdownConverter.OpenPassword = "open-password";
```

## Sample8.cs - Asynchronous Methods

```csharp
string markdown = await excelToMarkdownConverter.ConvertToMarkdownAsync(excelBytes, cancellationToken);
```

## Sample9.cs - Code Sample - Convert Excel XLSX to Markdown

```csharp
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class ExcelToMarkdownController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;
        public ExcelToMarkdownController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ConvertExcelToMarkdown(ExcelToMarkdownViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            // Create the Excel to Markdown converter instance with default options
            ExcelToMarkdownConverter excelToMarkdownConverter = new ExcelToMarkdownConverter();

            // Optionally set the password to open a password-protected Excel workbook
            if (!string.IsNullOrEmpty(model.OpenPassword))
                excelToMarkdownConverter.OpenPassword = model.OpenPassword;

            // Set whether to convert only the first worksheet or all the worksheets of the workbook
            excelToMarkdownConverter.ConvertOnlyFirstWorksheet = model.ConvertOnlyFirstWorksheet;

            // Set whether the name of each worksheet is written as a heading before its content
            excelToMarkdownConverter.DisplayWorksheetTitle = model.DisplayWorksheetTitle;

            // Set whether the formulas are calculated again during the conversion
            excelToMarkdownConverter.RecalculateFormulas = model.RecalculateFormulas;

            // Write the pictures as their alternative text or embed their images in the Markdown text
            excelToMarkdownConverter.ImageMode = model.ImageMode == "Embed" ? ExcelToMarkdownImageMode.Embed : ExcelToMarkdownImageMode.None;

            byte[] inputExcelBytes = null;
            string outputFileName = null;

            // If an uploaded file exists, use it with priority
            if (model.ExcelFile != null && model.ExcelFile.Length > 0)
            {
                try
                {
                    using var ms = new MemoryStream();
                    await model.ExcelFile.CopyToAsync(ms);
                    inputExcelBytes = ms.ToArray();
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to read the uploaded Excel file", ex);
                }

                outputFileName = Path.GetFileNameWithoutExtension(model.ExcelFile.FileName) + ".md";
            }
            else
            {
                // Otherwise, fall back to the URL
                string excelUrl = model.ExcelFileUrl?.Trim();
                if (string.IsNullOrWhiteSpace(excelUrl))
                    throw new Exception("No Excel file provided: upload a file or specify a URL");

                try
                {
                    if (excelUrl.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
                    {
                        string localPath = new Uri(excelUrl).LocalPath;
                        inputExcelBytes = await System.IO.File.ReadAllBytesAsync(localPath);
                    }
                    else
                    {
                        using var httpClient = new System.Net.Http.HttpClient();
                        inputExcelBytes = await httpClient.GetByteArrayAsync(excelUrl);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Could not download the Excel file from URL", ex);
                }

                outputFileName = Path.GetFileNameWithoutExtension(model.ExcelFileUrl) + ".md";
            }

            // Convert the Excel workbook to Markdown
            string markdown = excelToMarkdownConverter.ConvertToMarkdown(inputExcelBytes);

            // Encode the Markdown text as UTF-8 bytes
            byte[] outputMarkdownBytes = Encoding.UTF8.GetBytes(markdown);

            // Return the Markdown text as a downloadable file
            return File(outputMarkdownBytes, "text/markdown; charset=utf-8", outputFileName);
        }

        private ExcelToMarkdownViewModel SetViewModel()
        {
            var model = new ExcelToMarkdownViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "ExcelToMarkdown".Length);

            model.ExcelFileUrl = rootUrl + "/DemoFiles/Excel/Excel_Document.xlsx";

            return model;
        }
    }
}
```
