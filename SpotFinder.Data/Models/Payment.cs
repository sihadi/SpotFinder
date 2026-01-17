namespace SpotFinder.Data.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public decimal Montant { get; set; }
        public PaymentMethod Methode { get; set; }
        public PaymentStatus Status { get; set; }
        public string? TransactionId { get; set; }
        public DateTime DatePaiement { get; set; } = DateTime.Now;
        public string? Notes { get; set; }

        // Navigation
        public Reservation Reservation { get; set; } = null!;
    }
}