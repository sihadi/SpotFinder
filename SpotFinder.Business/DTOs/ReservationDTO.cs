using SpotFinder.Data.Models;

namespace SpotFinder.Business.DTOs
{
    public class CreateReservationDTO
    {
        public int ParkingSpotId { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string? Immatriculation { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public PaymentMethod MethodePaiement { get; set; }
    }

    public class ReservationDetailsDTO
    {
        public int Id { get; set; }
        public string NumeroReservation { get; set; } = string.Empty;
        public string NomClient { get; set; } = string.Empty;
        public string EmailClient { get; set; } = string.Empty;
        public string TelephoneClient { get; set; } = string.Empty;
        public string? Immatriculation { get; set; }
        public string NumeroPlace { get; set; } = string.Empty;
        public string TypePlace { get; set; } = string.Empty;
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public decimal MontantTotal { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? QRCodeBase64 { get; set; }
        public PaymentDetailsDTO? Payment { get; set; }
    }
}