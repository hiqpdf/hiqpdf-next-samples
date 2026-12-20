# Using HiQPdf Next for .NET in AWS Elastic Beanstalk on Linux

HiQPdf Next for .NET is a library that can be integrated into applications running in AWS Elastic Beanstalk on Linux to create and process PDF documents.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/publish-to-aws-elastic-beanstalk-linux.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.yaml` | Install the Required Packages | 26 |
| `Sample2.conf` | Raise the Proxy Limits | 2 |
| `Sample3.xml` | Include the Files in the Publish Output | 4 |
| `Sample4.sh` | Publish and Package the Application | 1 |

## Sample1.yaml - Install the Required Packages

```yaml
packages:
  yum:
    nss: []
    at-spi2-atk: []
    cairo: []
    pango: []
    dejavu-sans-fonts: []
    dejavu-serif-fonts: []
    dejavu-sans-mono-fonts: []
files:
  "/etc/fonts/local.conf":
    mode: "000644"
    owner: root
    group: root
    content: |
      <fontconfig>
        <alias>
          <family>sans-serif</family>
          <prefer><family>DejaVu Sans</family></prefer>
        </alias>
      </fontconfig>
container_commands:
  01_hiqpdf_loadhtml:
    command: "chmod +x hiqpdf_runtimes/linux-x64/native/hiqpdf_loadhtml"
  02_hiqpdf_pdfprocessor:
    command: "chmod +x hiqpdf_runtimes/linux-x64/native/hiqpdf_pdfprocessor"
```

## Sample2.conf - Raise the Proxy Limits

```nginx
proxy_read_timeout 300;
client_max_body_size 50M;
```

## Sample3.xml - Include the Files in the Publish Output

```xml
<ItemGroup>
  <None Include=".ebextensions\**" CopyToPublishDirectory="PreserveNewest" />
  <None Include=".platform\**" CopyToPublishDirectory="PreserveNewest" />
</ItemGroup>
```

## Sample4.sh - Publish and Package the Application

```bash
dotnet publish -c Release -r linux-x64 --self-contained false -o publish
```
