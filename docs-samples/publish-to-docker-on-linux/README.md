# Publish HiQPdf Next ASP.NET Demo to Docker on Linux

This guide explains how to build and run a Docker container for a published ASP.NET Core application using HiQPdf Next on Linux.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/publish-to-docker-on-linux.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Publish the Demo Application to a Folder | 5 |
| `Sample2.Dockerfile` | Dockerfile for Linux Ubuntu 24.04 with Preinstalled ASP.NET Core Runtime 10.0 | 31 |
| `Sample3.Dockerfile` | Dockerfile for Linux Debian 12 with Preinstalled ASP.NET Core Runtime 8.0 | 31 |
| `Sample4.Dockerfile` | Dockerfile for Linux Ubuntu 22.04 with Preinstalled ASP.NET Core Runtime 8.0 | 31 |
| `Sample5.sh` | Build and Run the Container | 1 |
| `Sample6.sh` | Build and Run the Container | 1 |
| `Sample7.txt` | Build and Run the Container | 1 |
| `Sample8.sh` | Building for Linux ARM64 | 5 |
| `Sample9.Dockerfile` | Dockerfile for Linux Ubuntu 24.04 with Preinstalled ASP.NET Core Runtime 10.0 | 31 |
| `Sample10.Dockerfile` | Dockerfile for Linux Debian 12 with Preinstalled ASP.NET Core Runtime 8.0 | 31 |
| `Sample11.Dockerfile` | Dockerfile for Linux Ubuntu 22.04 with Preinstalled ASP.NET Core Runtime 8.0 | 31 |
| `Sample12.sh` | Build and Run the ARM64 Container | 1 |
| `Sample13.sh` | Build and Run the ARM64 Container | 1 |
| `Sample14.sh` | Build and Run the ARM64 Container | 1 |

## Sample1.sh - Publish the Demo Application to a Folder

```bash
# .NET 10, for the Dockerfile with the ASP.NET Core Runtime 10.0 base image
dotnet publish -c Release -r linux-x64 -o publish/linux-x64-net10.0 HiQPdf_Next_AspNetDemo_Linux_net10.0.csproj

# .NET 8, for the Dockerfile with the ASP.NET Core Runtime 8.0 base image
dotnet publish -c Release -r linux-x64 -o publish/linux-x64-net8.0 HiQPdf_Next_AspNetDemo_Linux_net8.0.csproj
```

## Sample2.Dockerfile - Dockerfile for Linux Ubuntu 24.04 with Preinstalled ASP.NET Core Runtime 10.0

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# Install HiQPdf dependencies
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/linux-x64-net10.0/ .

# Ensure execute permissions for HiQPdf HTML to PDF runtime
RUN chmod +x /app/hiqpdf_runtimes/linux-x64/native/hiqpdf_loadhtml

# Ensure execute permissions for HiQPdf PDF Processor runtime
RUN chmod +x /app/hiqpdf_runtimes/linux-x64/native/hiqpdf_pdfprocessor

# Expose the port used by the app
EXPOSE 28101

# Set the ASP.NET Core application to listen on port 28101
ENV ASPNETCORE_URLS=http://+:28101

# Start the application
ENTRYPOINT ["dotnet", "HiQPdf_Next_AspNetDemo_Linux_net10.0.dll"]
```

## Sample3.Dockerfile - Dockerfile for Linux Debian 12 with Preinstalled ASP.NET Core Runtime 8.0

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0

# Install HiQPdf dependencies
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/linux-x64-net8.0/ .

# Ensure execute permissions for HiQPdf HTML to PDF runtime
RUN chmod +x /app/hiqpdf_runtimes/linux-x64/native/hiqpdf_loadhtml

# Ensure execute permissions for HiQPdf PDF Processor runtime
RUN chmod +x /app/hiqpdf_runtimes/linux-x64/native/hiqpdf_pdfprocessor

# Expose the port used by the app
EXPOSE 28101

# Set the ASP.NET Core application to listen on port 28101
ENV ASPNETCORE_URLS=http://+:28101

# Start the application
ENTRYPOINT ["dotnet", "HiQPdf_Next_AspNetDemo_Linux_net8.0.dll"]
```

## Sample4.Dockerfile - Dockerfile for Linux Ubuntu 22.04 with Preinstalled ASP.NET Core Runtime 8.0

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy

# Install HiQPdf dependencies
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/linux-x64-net8.0/ .

# Ensure execute permissions for HiQPdf HTML to PDF runtime
RUN chmod +x /app/hiqpdf_runtimes/linux-x64/native/hiqpdf_loadhtml

# Ensure execute permissions for HiQPdf PDF Processor runtime
RUN chmod +x /app/hiqpdf_runtimes/linux-x64/native/hiqpdf_pdfprocessor

# Expose the port used by the app
EXPOSE 28101

# Set the ASP.NET Core application to listen on port 28101
ENV ASPNETCORE_URLS=http://+:28101

# Start the application
ENTRYPOINT ["dotnet", "HiQPdf_Next_AspNetDemo_Linux_net8.0.dll"]
```

## Sample5.sh - Build and Run the Container

```bash
docker build -t hiqpdf-next-demo-image-linux .
```

## Sample6.sh - Build and Run the Container

```bash
docker run -d -p 28101:28101 --name hiqpdf-next-demo-app-linux hiqpdf-next-demo-image-linux
```

## Sample7.txt - Build and Run the Container

```text
http://localhost:28101
```

## Sample8.sh - Building for Linux ARM64

```bash
# .NET 10, for the Dockerfile with the ASP.NET Core Runtime 10.0 base image
dotnet publish -c Release -r linux-arm64 -o publish/linux-arm64-net10.0 HiQPdf_Next_AspNetDemo_Linux.Arm64_net10.0.csproj

# .NET 8, for the Dockerfile with the ASP.NET Core Runtime 8.0 base image
dotnet publish -c Release -r linux-arm64 -o publish/linux-arm64-net8.0 HiQPdf_Next_AspNetDemo_Linux.Arm64_net8.0.csproj
```

## Sample9.Dockerfile - Dockerfile for Linux Ubuntu 24.04 with Preinstalled ASP.NET Core Runtime 10.0

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# Install HiQPdf dependencies
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/linux-arm64-net10.0/ .

# Ensure execute permissions for HiQPdf HTML to PDF runtime
RUN chmod +x /app/hiqpdf_runtimes/linux-arm64/native/hiqpdf_loadhtml

# Ensure execute permissions for HiQPdf PDF Processor runtime
RUN chmod +x /app/hiqpdf_runtimes/linux-arm64/native/hiqpdf_pdfprocessor

# Expose the port used by the app
EXPOSE 28101

# Set the ASP.NET Core application to listen on port 28101
ENV ASPNETCORE_URLS=http://+:28101

# Start the application
ENTRYPOINT ["dotnet", "HiQPdf_Next_AspNetDemo_Linux.Arm64_net10.0.dll"]
```

## Sample10.Dockerfile - Dockerfile for Linux Debian 12 with Preinstalled ASP.NET Core Runtime 8.0

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0

# Install HiQPdf dependencies
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/linux-arm64-net8.0/ .

# Ensure execute permissions for HiQPdf HTML to PDF runtime
RUN chmod +x /app/hiqpdf_runtimes/linux-arm64/native/hiqpdf_loadhtml

# Ensure execute permissions for HiQPdf PDF Processor runtime
RUN chmod +x /app/hiqpdf_runtimes/linux-arm64/native/hiqpdf_pdfprocessor

# Expose the port used by the app
EXPOSE 28101

# Set the ASP.NET Core application to listen on port 28101
ENV ASPNETCORE_URLS=http://+:28101

# Start the application
ENTRYPOINT ["dotnet", "HiQPdf_Next_AspNetDemo_Linux.Arm64_net8.0.dll"]
```

## Sample11.Dockerfile - Dockerfile for Linux Ubuntu 22.04 with Preinstalled ASP.NET Core Runtime 8.0

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy

# Install HiQPdf dependencies
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published ASP.NET Core app files from the publish folder into the image
COPY publish/linux-arm64-net8.0/ .

# Ensure execute permissions for HiQPdf HTML to PDF runtime
RUN chmod +x /app/hiqpdf_runtimes/linux-arm64/native/hiqpdf_loadhtml

# Ensure execute permissions for HiQPdf PDF Processor runtime
RUN chmod +x /app/hiqpdf_runtimes/linux-arm64/native/hiqpdf_pdfprocessor

# Expose the port used by the app
EXPOSE 28101

# Set the ASP.NET Core application to listen on port 28101
ENV ASPNETCORE_URLS=http://+:28101

# Start the application
ENTRYPOINT ["dotnet", "HiQPdf_Next_AspNetDemo_Linux.Arm64_net8.0.dll"]
```

## Sample12.sh - Build and Run the ARM64 Container

```bash
docker build -t hiqpdf-next-demo-image-linux-arm64 .
```

## Sample13.sh - Build and Run the ARM64 Container

```bash
docker build --platform linux/arm64 -t hiqpdf-next-demo-image-linux-arm64 .
```

## Sample14.sh - Build and Run the ARM64 Container

```bash
docker run -d --platform linux/arm64 -p 28101:28101 --name hiqpdf-next-demo-app-linux-arm64 hiqpdf-next-demo-image-linux-arm64
```
