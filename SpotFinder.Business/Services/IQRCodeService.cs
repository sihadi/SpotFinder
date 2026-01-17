namespace SpotFinder.Business.Services
{
    public interface IQRCodeService
    {
        string GenerateQRCode(string data);
        string GenerateReservationQRCode(int reservationId, string numeroReservation, string numeroPlace, DateTime dateDebut, DateTime dateFin);
    }
}