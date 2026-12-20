# Using HiQPdf Next for .NET in Azure Container Apps

HiQPdf Next for .NET is a library that can be integrated into applications running in Azure Container Apps to create and process PDF documents.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/publish-to-azure-container-apps.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Build the Container Image | 1 |
| `Sample2.Dockerfile` | Build the Container Image | 29 |
| `Sample3.sh` | Build the Container Image | 1 |
| `Sample4.sh` | Push the Image to Azure Container Registry | 3 |
| `Sample5.sh` | Push the Image to Azure Container Registry | 3 |
| `Sample6.sh` | Create the Container Apps Application | 12 |
| `Sample7.sh` | Troubleshooting | 2 |

## Sample1.sh - Build the Container Image

```bash
dotnet publish -c Release -r linux-x64 --self-contained false -o publish
```

## Sample2.Dockerfile - Build the Container Image

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# Install the packages required by the HTML to PDF Converter
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published application
COPY publish/ .

# Ensure execute permissions for the HTML to PDF Converter runtime
RUN chmod +x /app/hiqpdf_runtimes/linux-x64/native/hiqpdf_loadhtml

# Ensure execute permissions for the PDF Processor runtime
RUN chmod +x /app/hiqpdf_runtimes/linux-x64/native/hiqpdf_pdfprocessor

# Listen on port 8080
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Start the application
ENTRYPOINT ["dotnet", "MyApp.dll"]
```

## Sample3.sh - Build the Container Image

```bash
docker build --platform linux/amd64 -t pdf-app .
```

## Sample4.sh - Push the Image to Azure Container Registry

```bash
az group create --name pdf-app-rg --location eastus
az acr create --resource-group pdf-app-rg --name myregistry --sku Basic --admin-enabled true
az acr credential show --name myregistry --query "passwords[0].value" -o tsv
```

## Sample5.sh - Push the Image to Azure Container Registry

```bash
docker login myregistry.azurecr.io -u myregistry
docker tag pdf-app myregistry.azurecr.io/pdf-app:1
docker push myregistry.azurecr.io/pdf-app:1
```

## Sample6.sh - Create the Container Apps Application

```bash
az extension add --name containerapp --upgrade --yes
az provider register --namespace Microsoft.App --wait
az provider register --namespace Microsoft.OperationalInsights --wait

az containerapp env create --name pdf-env --resource-group pdf-app-rg --location eastus

az containerapp create --name pdf-app --resource-group pdf-app-rg --environment pdf-env \
  --image myregistry.azurecr.io/pdf-app:1 --registry-server myregistry.azurecr.io \
  --registry-username myregistry \
  --registry-password "$(az acr credential show --name myregistry --query 'passwords[0].value' -o tsv)" \
  --ingress external --target-port 8080 --cpu 2 --memory 4Gi --min-replicas 1 --max-replicas 3 \
  --query properties.configuration.ingress.fqdn -o tsv
```

## Sample7.sh - Troubleshooting

```bash
az containerapp logs show --name pdf-app --resource-group pdf-app-rg --type console --tail 100
az containerapp logs show --name pdf-app --resource-group pdf-app-rg --type system --tail 50
```
