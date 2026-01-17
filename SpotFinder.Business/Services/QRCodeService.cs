using QRCoder;
using System.Drawing;

namespace SpotFinder.Business.Services
{
    public class QRCodeService : IQRCodeService
    {
        public string GenerateQRCode(string data)
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);

            byte[] qrCodeBytes = qrCode.GetGraphic(20);
            return Convert.ToBase64String(qrCodeBytes);
        }

        public string GenerateReservationQRCode(int reservationId, string numeroReservation,
            string numeroPlace, DateTime dateDebut, DateTime dateFin)
        {
            var qrData = $"SPOTFINDER|RES:{numeroReservation}|PLACE:{numeroPlace}|" +
                        $"DEBUT:{dateDebut:yyyy-MM-dd HH:mm}|FIN:{dateFin:yyyy-MM-dd HH:mm}|" +
                        $"ID:{reservationId}";

            return GenerateQRCode(qrData);
        }
    }
}