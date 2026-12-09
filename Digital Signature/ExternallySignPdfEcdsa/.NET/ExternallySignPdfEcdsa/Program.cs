using Syncfusion.Pdf.Parsing;
using Syncfusion.Pdf.Security;
using Syncfusion.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using System.Numerics;
using System.Formats.Asn1;

//Load the PDF document
PdfLoadedDocument loadedDocument = new PdfLoadedDocument(@"Data/Input.pdf");

//Creates a digital signature.
PdfSignature signature = new PdfSignature(loadedDocument, loadedDocument.Pages[0], null, "Signature");
//Sets the signature information.
signature.Bounds = new RectangleF(new PointF(0, 0), new SizeF(100, 30));
signature.Settings.CryptographicStandard = CryptographicStandard.CADES;
signature.Settings.DigestAlgorithm = DigestAlgorithm.SHA256;

//Create an external signer.
IPdfExternalSigner externalSignature = new ExternalSigner("SHA256");
string PublicCert = File.ReadAllText(@"Data/PublicCert.base64.txt");
//Add public certificates.
List <X509Certificate2> certificates = new List<X509Certificate2>();
certificates.Add(new X509Certificate2(Convert.FromBase64String(PublicCert)));
signature.AddExternalSigner(externalSignature, certificates, null);

//Save the document
loadedDocument.Save(@"Output/Output.pdf");
//Close the document.
loadedDocument.Close(true);

//Create the external signer class and sign the document hash.
class ExternalSigner : IPdfExternalSigner
{
    private string _hashAlgorithm;
    public string HashAlgorithm
    {
        get { return _hashAlgorithm; }
    }

    public ExternalSigner(string hashAlgorithm)
    {
        _hashAlgorithm = hashAlgorithm;
    }
    public byte[] Sign(byte[] message, out byte[] timeStampResponse)
    {
        timeStampResponse = null;
        X509Certificate2 digitalID = new X509Certificate2(File.ReadAllBytes(@"Data/ECDSA.pfx"), "password123");
        //Gets the ECDSA private key.
        using (ECDsa ecdsa = digitalID.GetECDsaPrivateKey())
        {
            if (ecdsa != null)
            {
                //Signs the data and gets the signature in IEEE P1363 (r || s) format.
                //Replace this call with your HSM, token or cloud service call if applicable.
                byte[] p1363Signature = ecdsa.SignData(message, HashAlgorithmName.SHA256, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
                //Converts the IEEE P1363 signature to the DER format required by the PDF signature.
                return EcdsaUtil.ToDer(p1363Signature);
            }
        }
        return null;
    }
}
public static class EcdsaUtil
{
    //Converts an IEEE P1363 (r || s) signature to a DER encoded ECDSA signature.
    public static byte[] ToDer(byte[] raw)
    {
        if (raw == null || raw.Length == 0 || raw.Length % 2 != 0)
            throw new ArgumentException("Invalid IEEE P1363 signature length.");

        //Splits the signature into r and s values.
        int n = raw.Length / 2;
        BigInteger r = new BigInteger(raw.AsSpan(0, n), isUnsigned: true, isBigEndian: true);
        BigInteger s = new BigInteger(raw.AsSpan(n), isUnsigned: true, isBigEndian: true);

        //Writes SEQUENCE { INTEGER r, INTEGER s } in the DER format.
        AsnWriter writer = new AsnWriter(AsnEncodingRules.DER);
        using (writer.PushSequence())
        {
            writer.WriteInteger(r);
            writer.WriteInteger(s);
        }
        return writer.Encode();
    }
}