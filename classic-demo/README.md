# HiQPdf Classic demo on the Next engine

The source code of the `HiQPdf-Classic-Demo-v19.1.0.zip` archive from the [downloads page](https://www.hiqpdf.com/downloads), unchanged. It is the ASP.NET Core demo application of HiQPdf Classic, written with the Classic API in the `HiQPdf` namespace, and it references the `HiQPdf.Windows`, `HiQPdf.Linux` and `HiQPdf.MacOS` packages. These packages keep the Classic API and render the pages with the Chromium engine of HiQPdf Next.

An application built on HiQPdf Classic reaches the same state when its package reference is replaced with one of these packages. The demo therefore shows what Classic code produces on the new engine before you change anything in your own project.

## Projects

| Suffix in the project name | Package it references | Target |
|---|---|---|
| `_Windows` | `HiQPdf.Windows` | Windows x64 |
| `_Windows.Arm64` | `HiQPdf.Windows.Arm64` | Windows ARM64 |
| `_Linux` | `HiQPdf.Linux` | Linux x64 |
| `_Linux.Arm64` | `HiQPdf.Linux.Arm64` | Linux ARM64 |
| `_MacOS` | `HiQPdf.MacOS` | macOS on Apple Silicon |
| `_MultiPlatform` | `HiQPdf.Windows` and `HiQPdf.Linux` | Windows x64 and Linux x64 in one application |
| `_MultiPlatform.Arm64` | `HiQPdf.Windows.Arm64` and `HiQPdf.Linux.Arm64` | Windows ARM64 and Linux ARM64 in one application |

Each of them exists for .NET 10 (`_net10.0`) and for .NET 8 (`_net8.0`), over one set of source files, with separate `bin` and `obj` subfolders. The `HiQPdf.Next.Samples.<Platform>.sln` files in the root of the repository include the `_net10.0` project of their platform.

## Run it

From the `AspNetDemo` folder, with the project of your platform:

```bash
dotnet run --project HiQPdf_Classic_AspNetDemo_Windows_net10.0.csproj
```

The demo opens at `http://localhost:28150`, the address from `Properties/launchSettings.json`. To publish it give the project its own output folder:

```bash
dotnet publish -c Release -r win-x64 -o publish/windows-x64-net10.0 HiQPdf_Classic_AspNetDemo_Windows_net10.0.csproj
```

The published application listens on `http://localhost:5000` unless `--urls` or the `ASPNETCORE_URLS` environment variable gives another address.

## Options that exist only in HiQPdf Next

A Classic converter creates a HiQPdf Next converter for each conversion. The `NextConverterCreated` event receives that converter, and the handler sets on it the options the Classic API does not have. The Convert HTML to PDF page selects PDF/A-2, PDF/A-3, PDF/A-4, PDF/UA or WTPDF in this way, and the Create Electronic Invoice page embeds the invoice XML:

```csharp
htmlToPdfConverter.NextConverterCreated += nextConverter =>
{
    nextConverter.Document.PdfStandard = HiQPdf.Next.PdfStandard.PdfA3b;
    nextConverter.Document.AddElectronicInvoice(invoice);
    nextConverter.Document.Viewer.PageMode = HiQPdf.Next.PdfPageMode.Attachments;
};
```

## Linux and macOS

On Linux the rendering engine needs a few system libraries, listed in [Getting Started on Linux](https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/getting-started-on-linux.htm). On macOS it needs none.

Some pages create fonts or images from `System.Drawing` objects: those that draw text with a system font or place a `System.Drawing.Image`, and Convert HTML to Image, which returns a `System.Drawing.Image`. On Linux and macOS these pages also need libgdiplus, the native library behind System.Drawing. Azure App Service for Linux has it installed. Elsewhere:

```bash
apt-get install libgdiplus        # Debian and Ubuntu; on Red Hat and Amazon Linux the package comes from EPEL
brew install mono-libgdiplus      # macOS
```

On a Mac with Apple Silicon .NET does not search the Homebrew folder, so link the library in the folder of the application, which is the build output folder or the publish folder:

```bash
ln -s /opt/homebrew/lib/libgdiplus.dylib libgdiplus.dylib
```

A clean build or a new publish creates the folder again and the link has to be made again. When the library is missing, the error page of the demo names the library that could not be loaded. The other pages do not use it.

## Serial number

The pages assign the `SerialNumber` property of the Classic converter and document objects, as a Classic application does. The HTML to PDF serial number of version 19 is the same for HiQPdf Classic and HiQPdf Next, so the serial number of a Classic application on version 19 works unchanged. Without a valid serial number the documents carry the evaluation stamp.

The two ways of moving a Classic application to the new engine are described in the [migration guide](https://www.hiqpdf.com/hiqpdf-classic-to-next-migration).
