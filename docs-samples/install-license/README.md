# License Installation

After purchasing the product, you will receive a serial number string. To unlock the product and remove the evaluation message from the generated PDF documents and images, you must set the static Licensing.SerialNumber field in your application.

Source topic: https://www.hiqpdf.com/documentation/hiqpdf-next-dotnet/html/install-license.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Setting the Global Serial Number | 3 |

## Sample1.cs - Setting the Global Serial Number

```csharp
// Replace the demo serial number with the serial number received upon purchase
// to run the converter in licensed mode
Licensing.SerialNumber = "your-serial-number";
```
