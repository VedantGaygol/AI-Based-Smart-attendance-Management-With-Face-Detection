using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using QRCoder;
using ZXing;
using ZXing.Common;
using ZXing.Windows.Compatibility;

namespace SmartAttendanceManagementSystem.Services
{
    public class QRService
    {
        public void GenerateQR(string employeeId, string savePath)
        {
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(employeeId, QRCodeGenerator.ECCLevel.Q);
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    using (Bitmap qrCodeImage = qrCode.GetGraphic(20))
                    {
                        qrCodeImage.Save(savePath, ImageFormat.Png);
                    }
                }
            }
        }

        public string ReadQR(Bitmap bitmap)
        {
            try
            {
                if (bitmap == null) return null;

                var reader = new ZXing.Windows.Compatibility.BarcodeReader();
                reader.AutoRotate = true;
                reader.Options.TryHarder = true;
                reader.Options.PossibleFormats = new System.Collections.Generic.List<BarcodeFormat> { BarcodeFormat.QR_CODE };
                
                var result = reader.Decode(bitmap);
                if (result != null)
                {
                    return result.Text;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading QR: " + ex.Message);
            }
            return null;
        }
    }
}
