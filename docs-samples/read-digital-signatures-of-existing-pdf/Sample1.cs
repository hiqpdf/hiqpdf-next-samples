byte[] certificateData = signature.GetCertificate();
if (certificateData != null)
{
    // Trust, validity and revocation are checked by the application
    using X509Certificate2 certificate = new X509Certificate2(certificateData);
    Console.WriteLine("Certificate valid between {0} and {1}", certificate.NotBefore, certificate.NotAfter);
}
