using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QRCoder;

using System.Drawing;
using System.IO;
using System.Drawing.Imaging;

namespace sales_buy
{
    public static class QRHelper
    {
        public static string GenerateQR(string qrText, int orderId)
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Kenzyailla",
                "QR"
            );

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string qrFile = Path.Combine(folder, $"QRCode_{orderId}.png");

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);

            using (Bitmap qrImage = qrCode.GetGraphic(20))
            {
                qrImage.Save(qrFile, ImageFormat.Png);
            }

            return qrFile;
        }
    }
}
