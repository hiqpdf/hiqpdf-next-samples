using System;
using System.IO;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using HiQPdf_Next_AspNetDemo.Models;

using HiQPdf.Next;

namespace HiQPdf_Next_AspNetDemo.Controllers
{
    public class AddExcelToPdfDocumentsController : Controller
    {
        private readonly IWebHostEnvironment m_hostingEnvironment;

        public AddExcelToPdfDocumentsController(IWebHostEnvironment hostingEnvironment)
        {
            m_hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Index()
        {
            var model = SetViewModel();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePdf(AddExcelToPdfDocumentsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the serial number received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.SerialNumber = "your-serial-number";

            byte[] inputExcelBytes = await ReadExcelFile(model.ExcelFile, model.ExcelFileUrl);

            PdfDocumentCreateSettings pdfCreateSettings = new PdfDocumentCreateSettings()
            {
                PageSize = PdfPageSize.A4,
                PageOrientation = PdfPageOrientation.Portrait,
                Margins = new PdfMargins(36, 36, 36, 36),
                PdfStandard = model.PdfStandard,
                Language = "en-US"
            };

            using PdfDocument pdfDocument = new PdfDocument(pdfCreateSettings);
            pdfDocument.Properties.Title = "Excel Content in a PDF Document";

            string fontFilePath = Path.Combine(GetDemoFontsPath(), "DejaVuSerif.ttf");
            PdfBaseFont baseFont = PdfFontManager.CreateBaseFont(fontFilePath);
            PdfFont titleFont = PdfFontManager.CreateFont(baseFont, 16f, PdfFontStyle.Bold, PdfColor.DarkBlue);
            PdfFont textFont = PdfFontManager.CreateFont(baseFont, 10f, PdfFontStyle.Normal, PdfColor.Black);

            // Elements created with the PDF creator before the document content
            PdfTextElement titleElement = new PdfTextElement("Excel Content in a PDF Document", titleFont)
            {
                X = 0,
                Y = 0,
                Width = pdfDocument.ContentWidth,
                Alignment = PdfTextAlignment.Center
            };
            titleElement.Accessibility.StructureType = PdfStructureType.Heading1;
            float crtYPos = pdfDocument.AddText(titleElement).LastPageRectangle.Bounds.Bottom + 10;

            PdfTextElement introElement = new PdfTextElement(
                "The text above and this paragraph are text elements of the PDF document. The worksheets of the Excel " +
                "workbook start below them and continue on new pages when they do not fit in this one. " +
                "The elements added after the Excel content go to its last page, below it.", textFont)
            {
                X = 0,
                Y = crtYPos,
                Width = pdfDocument.ContentWidth
            };
            crtYPos = pdfDocument.AddText(introElement).LastPageRectangle.Bounds.Bottom + 15;

            // The Excel workbook rendered in the PDF document, from the given position of the current
            // page and inside the page margins. The X position is kept on the next pages
            PdfExcelElement excelElement = new PdfExcelElement(inputExcelBytes)
            {
                X = model.ElementX,
                Y = crtYPos,
                // 0 extends the content to the right margin of the page
                Width = model.ElementWidth,
                Zoom = model.ElementZoom,
                // An element wider than the content area, such as a picture, is scaled down to fit it or the content keeps its size
                FitWideContentToPage = model.FitWideContentToPage,
                // The column widths and the row heights of the worksheets are kept, or the cells take
                // the size of their content
                KeepColumnWidths = model.KeepColumnWidths,
                KeepRowHeights = model.KeepRowHeights,
                // The worksheets to render and how they are separated
                ConvertOnlyFirstWorksheet = model.ConvertOnlyFirstWorksheet,
                PageBreakBetweenWorksheets = model.PageBreakBetweenWorksheets,
                DisplayWorksheetTitle = model.DisplayWorksheetTitle,
                // The worksheets are laid out as Excel prints them or take the width of the content area
                UsePrintLayoutFromExcel = model.UsePrintLayoutFromExcel,
                // The formulas are calculated again or the results stored in the workbook are used
                RecalculateFormulas = model.RecalculateFormulas
            };

            PdfContentRenderInfo excelRenderInfo = pdfDocument.AddExcel(excelElement);

            // The rendered area reported for the last page places the elements after the content
            crtYPos = excelRenderInfo.LastPageRectangle.Bounds.Bottom + 15;

            PdfRectangleElement separator = new PdfRectangleElement(0, crtYPos, pdfDocument.ContentWidth, 1)
            {
                FillColor = PdfColor.DarkBlue,
                BorderColor = null
            };
            pdfDocument.AddRectangle(separator);

            PdfTextElement closingElement = new PdfTextElement(
                string.Format("The Excel content was rendered on {0} page(s), from page {1} to page {2}. This text was added after it.",
                    excelRenderInfo.PagesCount, excelRenderInfo.FirstPageNumber, excelRenderInfo.LastPageNumber), textFont)
            {
                X = 0,
                Y = crtYPos + 8,
                Width = pdfDocument.ContentWidth
            };
            pdfDocument.AddText(closingElement);

            // The buffer to receive the generated PDF document
            byte[] outPdfBuffer = pdfDocument.Save();

            // Send the PDF file to browser
            FileResult fileResult = new FileContentResult(outPdfBuffer, "application/pdf");
            fileResult.FileDownloadName = "ExcelInPdfDocument.pdf";

            return fileResult;
        }

        private async Task<byte[]> ReadExcelFile(IFormFile excelFile, string excelFileUrl)
        {
            // If an uploaded file exists, use it with priority
            if (excelFile != null && excelFile.Length > 0)
            {
                try
                {
                    using var ms = new MemoryStream();
                    await excelFile.CopyToAsync(ms);
                    return ms.ToArray();
                }
                catch (Exception ex)
                {
                    throw new Exception("Failed to read the uploaded Excel file", ex);
                }
            }

            // Otherwise, fall back to the URL
            string excelUrl = excelFileUrl?.Trim();
            if (string.IsNullOrWhiteSpace(excelUrl))
                throw new Exception("No Excel file provided: upload a file or specify a URL");

            try
            {
                if (excelUrl.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
                {
                    string localPath = new Uri(excelUrl).LocalPath;
                    return await System.IO.File.ReadAllBytesAsync(localPath);
                }

                using var httpClient = new System.Net.Http.HttpClient();
                return await httpClient.GetByteArrayAsync(excelUrl);
            }
            catch (Exception ex)
            {
                throw new Exception("Could not download the Excel file from URL", ex);
            }
        }

        private AddExcelToPdfDocumentsViewModel SetViewModel()
        {
            var model = new AddExcelToPdfDocumentsViewModel();

            HttpRequest request = ControllerContext.HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            if (request.Host.Port != null)
                uriBuilder.Port = (int)request.Host.Port;
            uriBuilder.Path = request.PathBase.ToString() + request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();

            string currentPageUrl = uriBuilder.Uri.AbsoluteUri;
            string rootUrl = currentPageUrl.Substring(0, currentPageUrl.Length - "AddExcelToPdfDocuments".Length);

            model.ExcelFileUrl = rootUrl + "/DemoFiles/Excel/Excel_Document.xlsx";

            return model;
        }

        private string GetDemoFilesPath() => m_hostingEnvironment.ContentRootPath + "/wwwroot" + "/DemoFiles/";
        private string GetDemoFontsPath() => Path.Combine(GetDemoFilesPath(), "Fonts");
    }
}
