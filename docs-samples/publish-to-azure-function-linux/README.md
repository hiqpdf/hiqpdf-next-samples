# Using HiQPdf Next for .NET in Azure Functions on Linux

HiQPdf Next for .NET is a library that can be integrated into Azure Functions for Linux to create and process PDF documents.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/publish-to-azure-function-linux.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Install Only the Required Dependency Packages | 1 |
| `Sample2.cs` | Install Only the Required Dependency Packages | 1 |
| `Sample3.cs` | Set HTML Loader Path | 1 |
| `Sample4.cs` | Set PDF Processor Path | 1 |
| `Sample5.sh` | Install Required Linux Packages via SSH | 1 |
| `Sample6.sh` | Copy Runtime and Grant Execution Permission | 1 |
| `Sample7.sh` | Copy Runtime and Grant Execution Permission | 1 |
| `Sample8.sh` | Copy Runtime and Grant Execution Permission | 1 |
| `Sample9.sh` | Alternative: Deploy a Zip Archive Extracted in the Application Folder | 6 |
| `Sample10.cs` | Alternative: Deploy a Zip Archive Extracted in the Application Folder | 1 |
| `Sample11.sh` | Alternative: Deploy a Zip Archive Extracted in the Application Folder | 2 |
| `Sample12.sh` | Alternative: Deploy the Function App as a Container Image | 1 |
| `Sample13.Dockerfile` | Alternative: Deploy the Function App as a Container Image | 20 |
| `Sample14.sh` | Alternative: Deploy the Function App as a Container Image | 7 |

## Sample1.cs - Install Only the Required Dependency Packages

```csharp
Installation.ConfigureRuntime(true, null, "apt update && apt install -y libnss3 libatk-bridge2.0-0 libcairo2 libpango-1.0-0");
```

## Sample2.cs - Install Only the Required Dependency Packages

```csharp
PdfProcessorInstallation.ConfigureRuntime(true, null);
```

## Sample3.cs - Set HTML Loader Path

```csharp
converter.HtmlLoaderFilePath = "/tmp/hiqpdf_runtimes/linux-x64/native/hiqpdf_loadhtml";
```

## Sample4.cs - Set PDF Processor Path

```csharp
pdfProcessorComponent.PdfLoaderFilePath = "/tmp/hiqpdf_runtimes/linux-x64/native/hiqpdf_pdfprocessor";
```

## Sample5.sh - Install Required Linux Packages via SSH

```bash
apt update && apt install -y libnss3 libatk-bridge2.0-0 libcairo2 libpango-1.0-0
```

## Sample6.sh - Copy Runtime and Grant Execution Permission

```bash
cp -r /home/site/wwwroot/hiqpdf_runtimes /tmp/hiqpdf_runtimes
```

## Sample7.sh - Copy Runtime and Grant Execution Permission

```bash
chmod +x /tmp/hiqpdf_runtimes/linux-x64/native/hiqpdf_loadhtml
```

## Sample8.sh - Copy Runtime and Grant Execution Permission

```bash
chmod +x /tmp/hiqpdf_runtimes/linux-x64/native/hiqpdf_pdfprocessor
```

## Sample9.sh - Alternative: Deploy a Zip Archive Extracted in the Application Folder

```bash
az group create --name pdf-app-rg --location eastus
az appservice plan create --name pdf-plan --resource-group pdf-app-rg --is-linux --sku B2
az storage account create --name mystorage --resource-group pdf-app-rg --sku Standard_LRS
az functionapp create --name pdf-func --resource-group pdf-app-rg --plan pdf-plan \
  --storage-account mystorage --functions-version 4 \
  --runtime dotnet-isolated --runtime-version 10 --os-type Linux
```

## Sample10.cs - Alternative: Deploy a Zip Archive Extracted in the Application Folder

```csharp
Installation.ConfigureRuntime(false, null, "apt update && apt install -y libnss3 libatk-bridge2.0-0 libcairo2 libpango-1.0-0");
```

## Sample11.sh - Alternative: Deploy a Zip Archive Extracted in the Application Folder

```bash
dotnet publish -c Release -o publish
az functionapp deployment source config-zip --name pdf-func --resource-group pdf-app-rg --src publish.zip
```

## Sample12.sh - Alternative: Deploy the Function App as a Container Image

```bash
dotnet publish -c Release -r linux-x64 --self-contained false -o publish
```

## Sample13.Dockerfile - Alternative: Deploy the Function App as a Container Image

```dockerfile
FROM mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated10.0

# Install the packages required by the HTML to PDF Converter
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

ENV AzureWebJobsScriptRoot=/home/site/wwwroot \
    AzureFunctionsJobHost__Logging__Console__IsEnabled=true

# Copy the published function app
COPY publish/ /home/site/wwwroot

# Ensure execute permissions for the HTML to PDF Converter and PDF Processor runtimes
RUN chmod +x /home/site/wwwroot/hiqpdf_runtimes/linux-x64/native/hiqpdf_loadhtml \
    /home/site/wwwroot/hiqpdf_runtimes/linux-x64/native/hiqpdf_pdfprocessor
```

## Sample14.sh - Alternative: Deploy the Function App as a Container Image

```bash
docker build --platform linux/amd64 -t pdf-func .

az functionapp create --name pdf-func --resource-group pdf-app-rg --plan pdf-plan \
  --storage-account mystorage --functions-version 4 \
  --image myregistry.azurecr.io/pdf-func:1 --registry-server myregistry.azurecr.io \
  --registry-username myregistry \
  --registry-password "$(az acr credential show --name myregistry --query 'passwords[0].value' -o tsv)"
```
