# Using HiQPdf Next for .NET in AWS Elastic Beanstalk on Windows

HiQPdf Next for .NET is a library that can be integrated into applications running in AWS Elastic Beanstalk on Windows to create and process PDF documents.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/publish-to-aws-elastic-beanstalk-windows.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Publish and Package the Application | 1 |
| `Sample2.json` | Publish and Package the Application | 15 |

## Sample1.sh - Publish and Package the Application

```bash
dotnet publish -c Release -r win-x64 --self-contained false -o publish
```

## Sample2.json - Publish and Package the Application

```json
{
  "manifestVersion": 1,
  "deployments": {
    "aspNetCoreWeb": [
      {
        "name": "hiqpdf-app",
        "parameters": {
          "appBundle": "site.zip",
          "iisPath": "/",
          "iisWebSite": "Default Web Site"
        }
      }
    ]
  }
}
```
