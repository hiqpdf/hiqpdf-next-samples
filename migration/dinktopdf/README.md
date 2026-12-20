# Run DinkToPdf code on HiQPdf Next

`DinkToPdfAdapter.cs` is a single source file with the classes a [DinkToPdf](https://www.nuget.org/packages/DinkToPdf) project uses, under the same names and namespaces: `SynchronizedConverter`, `PdfTools`, `HtmlToPdfDocument`, `GlobalSettings`, `ObjectSettings`, `WebSettings`, `HeaderSettings`, `FooterSettings`, `LoadSettings`. Each `Convert` call is carried out by HiQPdf Next and its Chromium engine. Put the file in a project written for DinkToPdf or for [Haukcode.WkHtmlToPdfDotNet](https://www.nuget.org/packages/Haukcode.WkHtmlToPdfDotNet) and the project builds without code changes and without wkhtmltopdf. Since it is a file and not a package, it can be edited to fit the application.

| File | Role |
|---|---|
| [`DinkToPdfAdapter.cs`](DinkToPdfAdapter.cs) | The adapter; its first comment says where the result differs from DinkToPdf |
| [`Program.cs`](Program.cs) | Unchanged DinkToPdf code that creates an invoice with a header and a footer and converts a URL |
| [`DinkToPdfSample.csproj`](DinkToPdfSample.csproj) | The .NET 10 console project for the two files |

## Three changes in the project

**The packages.** DinkToPdf goes out, the HiQPdf Next package of the platform comes in: `HiQPdf.Next.Windows`, `HiQPdf.Next.Linux`, `HiQPdf.Next.MacOS`, an `.Arm64` variant, or `HiQPdf.Next` to have all the platforms.

```shell
dotnet remove package DinkToPdf
dotnet add package HiQPdf.Next.Windows
```

**The file.** `DinkToPdfAdapter.cs` is copied into the project.

**The start-up.** The `libwkhtmltox` files and their loader are deleted, and the serial number is set. From

```csharp
// the native wkhtmltopdf library, loaded from a file deployed with the application
var context = new CustomAssemblyLoadContext();
context.LoadUnmanagedLibrary(Path.Combine(Directory.GetCurrentDirectory(), "libwkhtmltox.dll"));

builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
```

to

```csharp
HiQPdf.Next.Licensing.SerialNumber = "your-serial-number";

builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
```

Everything else is left as it is. This code runs before and after the change:

```csharp
var doc = new HtmlToPdfDocument
{
    GlobalSettings = {
        ColorMode = ColorMode.Color,
        Orientation = Orientation.Portrait,
        PaperSize = PaperKind.A4,
        Margins = new MarginSettings { Top = 20, Bottom = 20, Left = 15, Right = 15 },
        DocumentTitle = "Invoice 1042"
    },
    Objects = {
        new ObjectSettings {
            PagesCount = true,
            HtmlContent = html,
            WebSettings = { DefaultEncoding = "utf-8" },
            HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
            FooterSettings = { FontName = "Arial", FontSize = 9, Center = "Invoice 1042" }
        }
    }
};

byte[] pdf = converter.Convert(doc);
```

## WkHtmlToPdfDotNet namespaces

For Haukcode.WkHtmlToPdfDotNet code, the `WKHTMLTOPDFDOTNET` symbol places the classes of the file in `WkHtmlToPdfDotNet` and `WkHtmlToPdfDotNet.Contracts`:

```xml
<PropertyGroup>
  <DefineConstants>$(DefineConstants);WKHTMLTOPDFDOTNET</DefineConstants>
</PropertyGroup>
```

## The settings and what they set

| DinkToPdf setting | HiQPdf Next member | Remark |
|---|---|---|
| `GlobalSettings.PaperSize`, `Orientation`, width of `ViewportSize` | `FitBrowserWindowToPage(pageSize, orientation, windowWidth)` | A4, portrait and a 1024 pixel window when not set |
| `GlobalSettings.Margins` | `Document.Margins` | converted to points; 10 mm for a margin that is not set |
| `GlobalSettings.DocumentTitle` | `Document.Properties.Title` |  |
| `GlobalSettings.Outline`, `OutlineDepth`, `ObjectSettings.IncludeInOutline` | `Document.GenerateDocumentOutline`, `OutlineHeadingSelectors` | bookmarks from the headings |
| `GlobalSettings.PageOffset` | `PageNumberOffset` and `TotalPagesOffset` of the header and footer |  |
| `GlobalSettings.Out` | the PDF is written to the file | `Convert` returns an empty array |
| `ObjectSettings.HtmlContent` | `ConvertHtmlToMemory` |  |
| `ObjectSettings.Page` | `ConvertUrlToMemory` | a URL or the path of a file |
| `ObjectSettings.ProduceForms` | `Document.GeneratePdfFormFields` |  |
| `WebSettings.Background` | `Document.PrintBackgrounds` |  |
| `WebSettings.PrintMediaType` | `MediaType` | `"print"` when true, otherwise `"screen"` |
| `WebSettings.EnableJavascript` | `RunJavaScript` |  |
| `LoadSettings.JSDelay` | `WaitBeforeConvert` | milliseconds become seconds, rounded up |
| `LoadSettings.ZoomFactor` | `BrowserZoom` | 1.5 becomes 150 |
| `LoadSettings.Username`, `Password` | `Authentication` |  |
| `LoadSettings.CustomHeaders`, `RepeatCustomHeaders` | `HttpHeaders`, `RepeatHttpHeaders` |  |
| `LoadSettings.Cookies` | `HttpCookies` |  |
| `LoadSettings.Post` (WkHtmlToPdfDotNet) | `HttpPostFields` |  |
| `LoadSettings.BlockLocalFileAccess` | `LocalFilesEnabled` | set to false |
| `HeaderSettings`, `FooterSettings` | `Document.PdfHtmlHeader.Html`, `PdfHtmlFooter.Html` | HTML built from `Left`, `Center`, `Right`, `FontName`, `FontSize`, `Line`, `Spacing` |
| `HeaderSettings.HtmUrl`, `FooterSettings.HtmUrl` (`HtmlUrl` in WkHtmlToPdfDotNet) | `HtmlSourceUrl` of the header and footer |  |
| several `ObjectSettings` | `PdfMerge` | one conversion for each object |

## Where the result differs

- The engine is Chromium, not the Qt WebKit of wkhtmltopdf. Line breaks and page breaks of a page made to look right in wkhtmltopdf can move. The CSS and JavaScript of today's browsers work.
- The header and footer are drawn from HTML. `[page]`, `[toPage]`, `[frompage]`, `[date]`, `[isodate]`, `[time]`, `[title]`, `[doctitle]`, `[webpage]`, `[sitepage]` and `[sitepages]` get their values; `[section]` and `[subsection]` are emptied. A header page given with `HtmUrl` uses `{page_number}` and `{total_pages}`, as no query string is sent to it.
- A document with more than one `ObjectSettings` is made of separate conversions that are merged, so the page numbers in headers and footers restart at each object.
- A conversion that fails raises `Error` and `Finished`, then throws the exception of the library. `PhaseChanged`, `ProgressChanged` and `Warning` are declared only.
- `SynchronizedConverter` runs conversions at the same time, with no queue.

Settings that compile and do nothing:

| Class | Settings |
|---|---|
| `GlobalSettings` | `ColorMode`, `UseCompression`, `DPI`, `ImageDPI`, `ImageQuality`, `Copies`, `Collate`, `DumpOutline`, `CookieJar`, the height of `ViewportSize` |
| `ObjectSettings` | `UseExternalLinks`, `UseLocalLinks`, `PagesCount`, `Encoding` |
| `WebSettings` | `LoadImages`, `EnableIntelligentShrinking`, `MinimumFontSize`, `DefaultEncoding`, `UserStyleSheet`, `enablePlugins` |
| `LoadSettings` | `StopSlowScript`, `DebugJavascript`, `LoadErrorHandling`, `Proxy` |

## Try the sample

```shell
dotnet run
dotnet run -- https://www.example.com
```

The program writes `invoice.pdf` and, when a URL is given, `page.pdf` on a landscape Letter page. The pages carry the evaluation mark while no serial number is set.

## Going further

Use the adapter to change the engine first. When you write new code, the API of the library needs fewer lines: [From DinkToPdf to HiQPdf Next](https://www.hiqpdf.com/dinktopdf-to-hiqpdf-next) pairs each DinkToPdf setting with its HiQPdf Next property, [from wkhtmltopdf to HiQPdf Next](https://www.hiqpdf.com/wkhtmltopdf-to-hiqpdf-next) does the same for the command line, and the [documentation](https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/) has the complete API.
