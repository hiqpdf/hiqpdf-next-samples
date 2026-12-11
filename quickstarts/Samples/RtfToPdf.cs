using HiQPdf.Next;

namespace HiQPdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- RtfToPdf [arguments]
    public static class RtfToPdf
    {
        public static void Run(string[] args)
        {
            // Set the serial number from an environment variable; without it the output is watermarked (demo mode).
            string? serialNumber = Environment.GetEnvironmentVariable("HIQPDF_SERIAL_NUMBER");
            if (!string.IsNullOrEmpty(serialNumber))
                Licensing.SerialNumber = serialNumber;

            string rtf = File.ReadAllText(args.Length > 0 ? args[0] : SampleFiles.Input("RTF_Document.rtf"));
            var converter = new RtfToPdfConverter();
            byte[] pdf = converter.ConvertStringToPdf(rtf);
            File.WriteAllBytes(SampleFiles.Output("rtf.pdf"), pdf);
            Console.WriteLine("output/rtf.pdf written");
        }
    }
}
