# Publish HiQPdf Next ASP.NET Demo to Docker on Windows

This guide explains how to build and run a Docker container for a published ASP.NET Core application using HiQPdf Next on Windows.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/publish-to-docker-on-windows.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Publish the Demo Application to a Folder | 5 |
| `Sample2.Dockerfile` | Dockerfile for Windows Server LTSC 2025 with Manually Installed ASP.NET Core Runtime 10.0 | 21 |
| `Sample3.Dockerfile` | Dockerfile for Windows Server LTSC 2022 with Manually Installed ASP.NET Core Runtime 8.0 | 21 |
| `Sample4.ps1` | Copy Fonts from Host to Local Build Context Folder | 9 |
| `Sample5.Dockerfile` | Dockerfile for Windows Server Core LTSC 2025 with Pre-Installed ASP.NET Core Runtime 10.0 | 30 |
| `Sample6.Dockerfile` | Dockerfile for Windows Server Core LTSC 2022 with Pre-Installed ASP.NET Core Runtime 8.0 | 30 |
| `Sample7.sh` | Build and Run the Container | 1 |
| `Sample8.sh` | Build and Run the Container | 1 |
| `Sample9.txt` | Build and Run the Container | 1 |

## Sample1.sh - Publish the Demo Application to a Folder

```bash
# .NET 10, for the Dockerfile with the ASP.NET Core Runtime 10.0 base image
dotnet publish -c Release -r win-x64 -o publish/windows-x64-net10.0 HiQPdf_Next_AspNetDemo_Windows_net10.0.csproj

# .NET 8, for the Dockerfile with the ASP.NET Core Runtime 8.0 base image
dotnet publish -c Release -r win-x64 -o publish/windows-x64-net8.0 HiQPdf_Next_AspNetDemo_Windows_net8.0.csproj
```

## Sample2.Dockerfile - Dockerfile for Windows Server LTSC 2025 with Manually Installed ASP.NET Core Runtime 10.0

```dockerfile
FROM mcr.microsoft.com/windows/server:ltsc2025

# Use PowerShell as default shell
SHELL ["powershell", "-Command"]

# Install .NET 10.0 ASP.NET Core Runtime from ZIP
RUN Invoke-WebRequest -Uri 'https://builds.dotnet.microsoft.com/dotnet/aspnetcore/Runtime/10.0.0/aspnetcore-runtime-10.0.0-win-x64.zip' -OutFile 'C:\\dotnet.zip'; \
    Expand-Archive -Path 'C:\\dotnet.zip' -DestinationPath 'C:\\dotnet'; \
    Remove-Item 'C:\\dotnet.zip' -Force

ENV DOTNET_ROOT=C:\dotnet

WORKDIR C:/app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/windows-x64-net10.0/ .

EXPOSE 28103
ENV ASPNETCORE_URLS=http://+:28103

ENTRYPOINT ["C:\\dotnet\\dotnet.exe", "C:\\app\\HiQPdf_Next_AspNetDemo_Windows_net10.0.dll"]
```

## Sample3.Dockerfile - Dockerfile for Windows Server LTSC 2022 with Manually Installed ASP.NET Core Runtime 8.0

```dockerfile
FROM mcr.microsoft.com/windows/server:ltsc2022

# Use PowerShell as default shell
SHELL ["powershell", "-Command"]

# Install .NET 8.0 ASP.NET Core Runtime from ZIP
RUN Invoke-WebRequest -Uri 'https://builds.dotnet.microsoft.com/dotnet/aspnetcore/Runtime/8.0.22/aspnetcore-runtime-8.0.22-win-x64.zip' -OutFile 'C:\\dotnet.zip'; \
    Expand-Archive -Path 'C:\\dotnet.zip' -DestinationPath 'C:\\dotnet'; \
    Remove-Item 'C:\\dotnet.zip' -Force

ENV DOTNET_ROOT=C:\dotnet

WORKDIR C:/app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/windows-x64-net8.0/ .

EXPOSE 28103
ENV ASPNETCORE_URLS=http://+:28103

ENTRYPOINT ["C:\\dotnet\\dotnet.exe", "C:\\app\\HiQPdf_Next_AspNetDemo_Windows_net8.0.dll"]
```

## Sample4.ps1 - Copy Fonts from Host to Local Build Context Folder

```powershell
$sourceFontsPath = Join-Path $env:SystemRoot "Fonts"
$targetFontsPath = ".\Fonts"
if (-not (Test-Path $targetFontsPath)) {
    New-Item -ItemType Directory -Path $targetFontsPath | Out-Null
}
# Copy font files
Get-ChildItem $sourceFontsPath -Include *.ttf, *.ttc, *.otf -Recurse |
    Where-Object Name -ne 'lucon.ttf' |
    Copy-Item -Destination $targetFontsPath -Force
```

## Sample5.Dockerfile - Dockerfile for Windows Server Core LTSC 2025 with Pre-Installed ASP.NET Core Runtime 10.0

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0-windowsservercore-ltsc2025

SHELL ["powershell", "-Command"]

# Copy fonts from build context into the image Fonts folder
COPY Fonts/ C:/Windows/Fonts/

# Register fonts in container's Windows registry
RUN $ErrorActionPreference = 'Stop'; \
    Get-ChildItem 'C:\Windows\Fonts' -Include *.ttf, *.ttc, *.otf -Recurse | ForEach-Object { \
        $file = $_.Name; \
        $name = [System.IO.Path]::GetFileNameWithoutExtension($file); \
        $regName = $name + ' (TrueType)'; \
        New-ItemProperty -Path 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Fonts' -Name $regName -PropertyType String -Value $file -Force | Out-Null \
    }

# Set working directory for the app
WORKDIR C:/app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/windows-x64-net10.0/ .

# Expose the application port
EXPOSE 28103

# Configure ASP.NET Core to listen on all interfaces and port 28103
ENV ASPNETCORE_URLS=http://+:28103

# Run the application
ENTRYPOINT ["powershell", "-Command", "Start-Sleep -Seconds 3; dotnet C:\\app\\HiQPdf_Next_AspNetDemo_Windows_net10.0.dll"]
```

## Sample6.Dockerfile - Dockerfile for Windows Server Core LTSC 2022 with Pre-Installed ASP.NET Core Runtime 8.0

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0-windowsservercore-ltsc2022

SHELL ["powershell", "-Command"]

# Copy fonts from build context into the image Fonts folder
COPY Fonts/ C:/Windows/Fonts/

# Register fonts in container's Windows registry
RUN $ErrorActionPreference = 'Stop'; \
    Get-ChildItem 'C:\Windows\Fonts' -Include *.ttf, *.ttc, *.otf -Recurse | ForEach-Object { \
        $file = $_.Name; \
        $name = [System.IO.Path]::GetFileNameWithoutExtension($file); \
        $regName = $name + ' (TrueType)'; \
        New-ItemProperty -Path 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Fonts' -Name $regName -PropertyType String -Value $file -Force | Out-Null \
    }

# Set working directory for the app
WORKDIR C:/app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/windows-x64-net8.0/ .

# Expose the application port
EXPOSE 28103

# Configure ASP.NET Core to listen on all interfaces and port 28103
ENV ASPNETCORE_URLS=http://+:28103

# Run the application
ENTRYPOINT ["dotnet", "C:\\app\\HiQPdf_Next_AspNetDemo_Windows_net8.0.dll"]
```

## Sample7.sh - Build and Run the Container

```bash
docker build -t hiqpdf-next-demo-image-windows .
```

## Sample8.sh - Build and Run the Container

```bash
docker run -d -p 28103:28103 --name hiqpdf-next-demo-app-windows hiqpdf-next-demo-image-windows
```

## Sample9.txt - Build and Run the Container

```text
http://localhost:28103
```
