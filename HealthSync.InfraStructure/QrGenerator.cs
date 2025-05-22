using HealthSync.Core.Interfaces;
using QRCoder; // Make sure this is present
using System.Drawing;
using System.IO;
using System.Threading.Tasks;

namespace HealthSync.InfraStructure;

public class QrGenerator : IQrGeneratorService
{
    public async Task<byte[]> GenerateQrAsync(string token)
    {
        using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
        using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(token, QRCodeGenerator.ECCLevel.Q))
        using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
        {
            byte[] qrCodeImage = qrCode.GetGraphic(20);
            return qrCodeImage;
        }
    }
}