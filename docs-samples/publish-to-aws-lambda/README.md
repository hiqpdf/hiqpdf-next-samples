# Using HiQPdf Next for .NET in AWS Lambda

HiQPdf Next for .NET is a library that can be integrated into AWS Lambda functions to create and process PDF documents.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/publish-to-aws-lambda.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.xml` | Create the Lambda Function Project | 14 |
| `Sample2.cs` | Create the Lambda Function Project | 30 |
| `Sample3.sh` | Build the Container Image | 1 |
| `Sample4.Dockerfile` | Build the Container Image | 18 |
| `Sample5.sh` | Build the Container Image | 1 |
| `Sample6.sh` | Build the Container Image | 2 |
| `Sample7.sh` | Push the Image and Create the Function | 4 |

## Sample1.xml - Create the Lambda Function Project

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <GenerateRuntimeConfigurationFiles>true</GenerateRuntimeConfigurationFiles>
    <AWSProjectType>Lambda</AWSProjectType>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Amazon.Lambda.Core" Version="2.5.0" />
    <PackageReference Include="Amazon.Lambda.APIGatewayEvents" Version="2.7.1" />
    <PackageReference Include="Amazon.Lambda.Serialization.SystemTextJson" Version="2.4.4" />
    <PackageReference Include="HiQPdf.Next.HtmlToPdf.Linux" Version="19.4.1" />
  </ItemGroup>
</Project>
```

## Sample2.cs - Create the Lambda Function Project

```csharp
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using HiQPdf.Next;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace PdfFunction;

public class Function
{
    public APIGatewayHttpApiV2ProxyResponse FunctionHandler(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        string url = null;
        request.QueryStringParameters?.TryGetValue("url", out url);

        HtmlToPdf converter = new HtmlToPdf();

        byte[] pdf = string.IsNullOrEmpty(url)
            ? converter.ConvertHtmlToMemory("<b>Hello World</b> from HiQPdf Next!", null)
            : converter.ConvertUrlToMemory(url);

        return new APIGatewayHttpApiV2ProxyResponse
        {
            StatusCode = 200,
            Body = Convert.ToBase64String(pdf),
            IsBase64Encoded = true,
            Headers = new Dictionary<string, string> { ["Content-Type"] = "application/pdf" }
        };
    }
}
```

## Sample3.sh - Build the Container Image

```bash
dotnet publish -c Release -r linux-x64 --self-contained false -o publish
```

## Sample4.Dockerfile - Build the Container Image

```dockerfile
FROM public.ecr.aws/lambda/dotnet:10

# Install the packages required by the HTML to PDF Converter and the DejaVu font families
RUN dnf install -y nss at-spi2-atk cairo pango dejavu-sans-fonts dejavu-serif-fonts dejavu-sans-mono-fonts && dnf clean all

# Set DejaVu Sans as the sans-serif font
RUN printf '<fontconfig><alias><family>sans-serif</family><prefer><family>DejaVu Sans</family></prefer></alias></fontconfig>' > /etc/fonts/local.conf

# Copy the published function
COPY publish/ ${LAMBDA_TASK_ROOT}

# Ensure execute permissions for the HTML to PDF Converter runtime
RUN chmod +x ${LAMBDA_TASK_ROOT}/hiqpdf_runtimes/linux-x64/native/hiqpdf_loadhtml

# The only writable folder of a Lambda function
ENV HOME=/tmp

CMD ["PdfFunction::PdfFunction.Function::FunctionHandler"]
```

## Sample5.sh - Build the Container Image

```bash
docker build --platform linux/amd64 --provenance=false --sbom=false -t pdf-function .
```

## Sample6.sh - Build the Container Image

```bash
dotnet publish -c Release -r linux-arm64 --self-contained false -o publish
docker build --platform linux/arm64 --provenance=false --sbom=false -t pdf-function .
```

## Sample7.sh - Push the Image and Create the Function

```bash
aws ecr create-repository --repository-name pdf-function --region us-east-1
aws ecr get-login-password --region us-east-1 | docker login --username AWS --password-stdin 123456789012.dkr.ecr.us-east-1.amazonaws.com
docker tag pdf-function:latest 123456789012.dkr.ecr.us-east-1.amazonaws.com/pdf-function:latest
docker push 123456789012.dkr.ecr.us-east-1.amazonaws.com/pdf-function:latest
```
