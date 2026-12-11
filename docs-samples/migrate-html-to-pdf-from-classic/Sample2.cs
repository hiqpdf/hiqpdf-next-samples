using HiQPdf;

HtmlToPdf converter = new HtmlToPdf();
converter.SerialNumber = "your-serial-number";
converter.NextConverterCreated += next =>
    next.Document.PdfStandard = HiQPdf.Next.PdfStandard.PdfUa1;

byte[] pdf = converter.ConvertUrlToMemory(url);
