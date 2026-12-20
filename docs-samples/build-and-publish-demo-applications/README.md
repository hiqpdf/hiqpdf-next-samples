# Build and Publish Demo Applications

This topic explains how to build and publish the HiQPdf Next ASP.NET demo applications which can be downloaded as a ZIP file from the HiQPdf website. It should be used after completing the Getting Started guide for Windows and the corresponding Getting Started guide for Linux. The topic includes instructions for the Windows, Linux, macOS and Cross-Platform demos, covering both x64 and ARM64 architectures.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/build-and-publish-demo-applications.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Windows x64 | 1 |
| `Sample2.sh` | Windows x64 | 1 |
| `Sample3.sh` | Windows x64 | 2 |
| `Sample4.sh` | Windows ARM64 | 1 |
| `Sample5.sh` | Windows ARM64 | 1 |
| `Sample6.sh` | Windows ARM64 | 2 |
| `Sample7.xml` | Change Target Framework | 3 |
| `Sample8.sh` | Linux x64 | 1 |
| `Sample9.sh` | Linux x64 | 1 |
| `Sample10.sh` | Linux x64 | 2 |
| `Sample11.sh` | Linux ARM64 | 1 |
| `Sample12.sh` | Linux ARM64 | 1 |
| `Sample13.sh` | Linux ARM64 | 2 |
| `Sample14.xml` | Change Target Framework | 3 |
| `Sample15.sh` | Build and Publish | 1 |
| `Sample16.sh` | Build and Publish | 1 |
| `Sample17.sh` | Build and Publish | 2 |
| `Sample18.xml` | Change Target Framework | 3 |
| `Sample19.sh` | Cross-Platform x64 | 1 |
| `Sample20.sh` | Cross-Platform x64 | 1 |
| `Sample21.sh` | Cross-Platform x64 | 2 |
| `Sample22.sh` | Cross-Platform x64 | 1 |
| `Sample23.sh` | Cross-Platform x64 | 2 |
| `Sample24.sh` | Cross-Platform x64 | 1 |
| `Sample25.sh` | Cross-Platform x64 | 2 |
| `Sample26.sh` | Cross-Platform ARM64 | 1 |
| `Sample27.sh` | Cross-Platform ARM64 | 1 |
| `Sample28.sh` | Cross-Platform ARM64 | 2 |
| `Sample29.sh` | Cross-Platform ARM64 | 1 |
| `Sample30.sh` | Cross-Platform ARM64 | 2 |
| `Sample31.xml` | Change Target Framework | 3 |
| `Sample32.xml` | Limit to a Specific Platform | 3 |
| `Sample33.xml` | Limit to a Specific Platform | 3 |

## Sample1.sh - Windows x64

```bash
dotnet build -c Release -r win-x64 HiQPdf_Next_AspNetDemo_Windows_net10.0.csproj
```

## Sample2.sh - Windows x64

```bash
dotnet publish -c Release -r win-x64 -o publish/windows-x64-net10.0 HiQPdf_Next_AspNetDemo_Windows_net10.0.csproj
```

## Sample3.sh - Windows x64

```bash
cd publish/windows-x64-net10.0
dotnet HiQPdf_Next_AspNetDemo_Windows_net10.0.dll
```

## Sample4.sh - Windows ARM64

```bash
dotnet build -c Release -r win-arm64 HiQPdf_Next_AspNetDemo_Windows.Arm64_net10.0.csproj
```

## Sample5.sh - Windows ARM64

```bash
dotnet publish -c Release -r win-arm64 -o publish/windows-arm64-net10.0 HiQPdf_Next_AspNetDemo_Windows.Arm64_net10.0.csproj
```

## Sample6.sh - Windows ARM64

```bash
cd publish/windows-arm64-net10.0
dotnet HiQPdf_Next_AspNetDemo_Windows.Arm64_net10.0.dll
```

## Sample7.xml - Change Target Framework

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
</PropertyGroup>
```

## Sample8.sh - Linux x64

```bash
dotnet build -c Release -r linux-x64 HiQPdf_Next_AspNetDemo_Linux_net10.0.csproj
```

## Sample9.sh - Linux x64

```bash
dotnet publish -c Release -r linux-x64 -o publish/linux-x64-net10.0 HiQPdf_Next_AspNetDemo_Linux_net10.0.csproj
```

## Sample10.sh - Linux x64

```bash
cd publish/linux-x64-net10.0
dotnet HiQPdf_Next_AspNetDemo_Linux_net10.0.dll
```

## Sample11.sh - Linux ARM64

```bash
dotnet build -c Release -r linux-arm64 HiQPdf_Next_AspNetDemo_Linux.Arm64_net10.0.csproj
```

## Sample12.sh - Linux ARM64

```bash
dotnet publish -c Release -r linux-arm64 -o publish/linux-arm64-net10.0 HiQPdf_Next_AspNetDemo_Linux.Arm64_net10.0.csproj
```

## Sample13.sh - Linux ARM64

```bash
cd publish/linux-arm64-net10.0
dotnet HiQPdf_Next_AspNetDemo_Linux.Arm64_net10.0.dll
```

## Sample14.xml - Change Target Framework

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
</PropertyGroup>
```

## Sample15.sh - Build and Publish

```bash
dotnet build -c Release -r osx-arm64 HiQPdf_Next_AspNetDemo_MacOS_net10.0.csproj
```

## Sample16.sh - Build and Publish

```bash
dotnet publish -c Release -r osx-arm64 -o publish/macos-net10.0 HiQPdf_Next_AspNetDemo_MacOS_net10.0.csproj
```

## Sample17.sh - Build and Publish

```bash
cd publish/macos-net10.0
dotnet HiQPdf_Next_AspNetDemo_MacOS_net10.0.dll
```

## Sample18.xml - Change Target Framework

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
</PropertyGroup>
```

## Sample19.sh - Cross-Platform x64

```bash
dotnet build -c Release HiQPdf_Next_AspNetDemo_MultiPlatform_net10.0.csproj
```

## Sample20.sh - Cross-Platform x64

```bash
dotnet publish -c Release -o publish/portable-net10.0 HiQPdf_Next_AspNetDemo_MultiPlatform_net10.0.csproj
```

## Sample21.sh - Cross-Platform x64

```bash
cd publish/portable-net10.0
dotnet HiQPdf_Next_AspNetDemo_MultiPlatform_net10.0.dll
```

## Sample22.sh - Cross-Platform x64

```bash
dotnet publish -c Release -r win-x64 -o publish/multiplatform-windows-x64-net10.0 HiQPdf_Next_AspNetDemo_MultiPlatform_net10.0.csproj
```

## Sample23.sh - Cross-Platform x64

```bash
cd publish/multiplatform-windows-x64-net10.0
dotnet HiQPdf_Next_AspNetDemo_MultiPlatform_net10.0.dll
```

## Sample24.sh - Cross-Platform x64

```bash
dotnet publish -c Release -r linux-x64 -o publish/multiplatform-linux-x64-net10.0 HiQPdf_Next_AspNetDemo_MultiPlatform_net10.0.csproj
```

## Sample25.sh - Cross-Platform x64

```bash
cd publish/multiplatform-linux-x64-net10.0
dotnet HiQPdf_Next_AspNetDemo_MultiPlatform_net10.0.dll
```

## Sample26.sh - Cross-Platform ARM64

```bash
dotnet build -c Release HiQPdf_Next_AspNetDemo_MultiPlatform.Arm64_net10.0.csproj
```

## Sample27.sh - Cross-Platform ARM64

```bash
dotnet publish -c Release -r win-arm64 -o publish/multiplatform-windows-arm64-net10.0 HiQPdf_Next_AspNetDemo_MultiPlatform.Arm64_net10.0.csproj
```

## Sample28.sh - Cross-Platform ARM64

```bash
cd publish/multiplatform-windows-arm64-net10.0
dotnet HiQPdf_Next_AspNetDemo_MultiPlatform.Arm64_net10.0.dll
```

## Sample29.sh - Cross-Platform ARM64

```bash
dotnet publish -c Release -r linux-arm64 -o publish/multiplatform-linux-arm64-net10.0 HiQPdf_Next_AspNetDemo_MultiPlatform.Arm64_net10.0.csproj
```

## Sample30.sh - Cross-Platform ARM64

```bash
cd publish/multiplatform-linux-arm64-net10.0
dotnet HiQPdf_Next_AspNetDemo_MultiPlatform.Arm64_net10.0.dll
```

## Sample31.xml - Change Target Framework

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
</PropertyGroup>
```

## Sample32.xml - Limit to a Specific Platform

```xml
<PropertyGroup>
  <RuntimeIdentifier>win-x64</RuntimeIdentifier>
</PropertyGroup>
```

## Sample33.xml - Limit to a Specific Platform

```xml
<PropertyGroup>
  <RuntimeIdentifier>linux-x64</RuntimeIdentifier>
</PropertyGroup>
```
