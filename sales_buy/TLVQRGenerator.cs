using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using QRCoder;
using System.Drawing.Imaging;
using System.Windows;
using System.Windows.Forms;
using System.Globalization;

namespace sales_buy
{
    public static class TLVQRGenerator
    {
        public static void GenerateQRCode(string sellerName, string sellerTaxNo, DateTime invoiceDate, double totalAmount, double totalTax, string invoiceNumber, string savePath)
        {
            try
            {
                // تأكد من أن المجلد موجود
                Directory.CreateDirectory(Path.GetDirectoryName(savePath));

                // بناء TLV
                string tlvBase64 = EncodeToTLVBase64(sellerName, sellerTaxNo, invoiceDate, totalAmount, totalTax);

                // توليد QR
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(tlvBase64, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                Bitmap qrImage = qrCode.GetGraphic(20);

                // حفظ الصورة
                qrImage.Save(savePath);
            }
            catch (Exception ex)
            {
                throw new Exception("حدث خطأ أثناء توليد QR: " + ex.Message);
            }
        }

        private static string EncodeToTLVBase64(string sellerName, string sellerTaxNo, DateTime invoiceDate, double totalAmount, double totalTax)
        {
            MemoryStream stream = new MemoryStream();

            void WriteTLV(int tag, string value)
            {
                byte[] valueBytes = Encoding.UTF8.GetBytes(value);
                stream.WriteByte((byte)tag);
                stream.WriteByte((byte)valueBytes.Length);
                stream.Write(valueBytes, 0, valueBytes.Length);
            }

            WriteTLV(1, sellerName);
            WriteTLV(2, sellerTaxNo);
            WriteTLV(3, invoiceDate.ToString("yyyy-MM-ddTHH:mm:ss"));
            WriteTLV(4, totalAmount.ToString("F2"));
            WriteTLV(5, totalTax.ToString("F2"));

            return Convert.ToBase64String(stream.ToArray());
        }


        public static string GenerateTLVQRCode(InvoiceData invoice, string folderPath)
        {
            string tlvData = $"\u0001{invoice.SellerName}\u0002{invoice.SellerTaxNo}\u0003{invoice.InvoiceDate:yyyy-MM-ddTHH:mm:ss}\u0004{invoice.TotalAmount:0.00}\u0005{invoice.TotalTax:0.00}";

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(tlvData, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);

            using (Bitmap qrCodeImage = qrCode.GetGraphic(20))
            {
                string filePath = Path.Combine(folderPath, $"QRCode_{invoice.InvoiceId}.png");
                Directory.CreateDirectory(folderPath);
                qrCodeImage.Save(filePath);
                return filePath;
            }
        }

    }

}


