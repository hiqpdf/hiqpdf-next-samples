# HiQPdf Next demo applications

The source code of the `HiQPdf-Next-v19.4.1.zip` archive from the [downloads page](https://www.hiqpdf.com/downloads), unchanged: an ASP.NET Core application with a page for every feature of the library and a console application that converts a URL to PDF.

## How the projects are organized

The source files of each demo exist once. What changes from one project file to another is the NuGet package and the .NET version, so you switch platform by opening another `.csproj`, without copying or editing code. Every project writes to its own `bin` and `obj` subfolder and the projects never overwrite each other's output.

| Suffix in the project name | Package it references | Target |
|---|---|---|
| `_Windows` | `HiQPdf.Next.Windows` | Windows x64 |
| `_Windows.Arm64` | `HiQPdf.Next.Windows.Arm64` | Windows ARM64 |
| `_Linux` | `HiQPdf.Next.Linux` | Linux x64 |
| `_Linux.Arm64` | `HiQPdf.Next.Linux.Arm64` | Linux ARM64 |
| `_MacOS` | `HiQPdf.Next.MacOS` | macOS on Apple Silicon |
| `_MultiPlatform` | `HiQPdf.Next.Windows` and `HiQPdf.Next.Linux` | Windows x64 and Linux x64 in one application |
| `_MultiPlatform.Arm64` | `HiQPdf.Next.Windows.Arm64` and `HiQPdf.Next.Linux.Arm64` | Windows ARM64 and Linux ARM64 in one application |

After the platform comes the .NET version: `_net10.0` for Visual Studio 2026 or the .NET 10 SDK, `_net8.0` for Visual Studio 2022 or the .NET 8 SDK. A full name looks like `HiQPdf_Next_AspNetDemo_Linux_net8.0.csproj`. Visual Studio 2022 cannot target .NET 10 and reports NETSDK1233 for a `_net10.0` project. For .NET 11 change `TargetFramework` to `net11.0` in a `_net10.0` project file.

The `HiQPdf.Next.Samples.<Platform>.sln` files in the root of the repository include the `_net10.0` projects of this folder.

## AspNetDemo

The application that runs online at [hiqpdf.com](https://www.hiqpdf.com/hiqpdf-next-aspnet-demo). Each page has a controller in `Controllers/` with the C# code of the feature, a model in `Models/` and a view in `Views/`. The pages cover:

- HTML to PDF: page layout, headers and footers, table of contents, outlines and links, page breaks, web fonts, cookies, HTTP headers, GET and POST, proxy, conversion triggering, parallel conversions, PDF/UA and PDF/A, security, viewer settings, digital signatures, electronic invoices, PDF forms from HTML forms
- HTML to image and HTML to Markdown
- Word, Excel, RTF and Markdown to PDF, and Word, Excel and RTF to Markdown
- Creating PDF documents from code and editing existing ones: text, images, shapes, HTML, annotations, attachments, forms, stamps, page operations, merge and split, signing, reading the signatures back, conversion to PDF/A and file size reduction
- Redaction and accessibility tagging
- PDF to text, to image and to Markdown, text search and image extraction
- Global Settings, where the serial number and the settings of the HTML renderer are changed while the application runs, and HTML to PDF Benchmark, which measures conversions running on several threads

Start it from the `AspNetDemo` folder with the project of your platform:

```bash
dotnet run --project HiQPdf_Next_AspNetDemo_Windows_net10.0.csproj
```

The browser opens at `http://localhost:28100`. This address and the launch of the browser are set in `Properties/launchSettings.json`, a file read by `dotnet run` and by Visual Studio during development only.

The styles, images and input documents are in `wwwroot`, which a build leaves in the project folder. Because of this the executable under `bin` does not find them when it is started directly. To run outside `dotnet run` and Visual Studio, publish the application, each project to a folder of its own, and start it from that folder:

```bash
dotnet publish -c Release -r win-x64 -o publish/windows-x64-net10.0 HiQPdf_Next_AspNetDemo_Windows_net10.0.csproj
cd publish/windows-x64-net10.0
dotnet HiQPdf_Next_AspNetDemo_Windows_net10.0.dll
```

A published application does not have `launchSettings.json` and listens on `http://localhost:5000`, the ASP.NET Core default. Add `--urls http://localhost:28100` to the command, or set `ASPNETCORE_URLS`, to choose another address.

## ConsoleDemo

One file, `Program.cs`, which parses a few options and converts the URL given as the last argument. From the `ConsoleDemo` folder:

```bash
dotnet run --project HiQPdf_Next_ConsoleDemo_Windows_net10.0.csproj -- "https://www.example.com"
```

The result is `output.pdf`: A4 pages, with the web page laid out in a browser window of 1024 pixels and scaled to the page width. Run the demo without arguments to see the list of options. They are written before the URL:

| Option | Meaning | Default |
|---|---|---|
| `/outFileName:<file>` | name of the PDF file | `output.pdf` |
| `/pageSize:<A4\|A3\|Letter\|Legal>` | PDF page size | `A4` |
| `/orientation:<Portrait\|Landscape>` | PDF page orientation | `Portrait` |
| `/wait:<seconds>` | time to wait before the conversion starts | `0` |
| `/layout:<name>` | `FitBrowserWindowToPage`, `LayoutAtPageWidth`, `PrintLikeChrome` or `PageWidthFromBrowserWindow` | `FitBrowserWindowToPage` |
| `/browserWidth:<pixels>` | browser window width, for `FitBrowserWindowToPage` and `PageWidthFromBrowserWindow` | `1024` |
| `/zoom:<percent>` | zoom of the HTML content, for `LayoutAtPageWidth`, `PrintLikeChrome` and `PageWidthFromBrowserWindow` | `100` |
| `/singlePage:<true\|false>` | all the content on one PDF page | `false` |

For example, a 1280 pixel window on A4 landscape pages, and the layout of the Save as PDF command of Chrome:

```bash
dotnet run --project HiQPdf_Next_ConsoleDemo_Windows_net10.0.csproj -- /outFileName:fit.pdf /browserWidth:1280 /orientation:Landscape "https://www.example.com"
dotnet run --project HiQPdf_Next_ConsoleDemo_Windows_net10.0.csproj -- /outFileName:chrome.pdf /layout:PrintLikeChrome "https://www.example.com"
```

## Serial number

Without a serial number the library runs in demo mode and stamps the documents it creates. The ASP.NET demo applies the serial number in one place, the `DemoSettings` class in `Models/`, and the Global Settings page changes it at run time. The console demo has the assignment at the start of `Program.cs`.

## Linux

Before the first run on Linux install the system packages of the rendering engine, listed in [Getting Started on Linux](https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/getting-started-on-linux.htm). macOS and Windows need nothing besides the NuGet package.
