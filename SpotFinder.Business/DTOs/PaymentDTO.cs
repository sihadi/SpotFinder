using SpotFinder.Data.Models;

namespace SpotFinder.Business.DTOs
{
    public class PaymentDetailsDTO
    {
        public int Id { get; set; }
        public decimal Montant { get; set; }
        public string Methode { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime DatePaiement { get; set; }
        public string? TransactionId { get; set; }
    }

    public class ProcessPaymentDTO
    {
        public int ReservationId { get; set; }
        public PaymentMethod Methode { get; set; }
        public string? CarteBancaireNumero { get; set; }
        public string? CarteBancaireNom { get; set; }
        public string? CarteBancaireCVV { get; set; }
        public string? CarteBancaireExpiration { get; set; }
    }
}