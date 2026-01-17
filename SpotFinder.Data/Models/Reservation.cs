namespace SpotFinder.Data.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public string NumeroReservation { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public int ParkingSpotId { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public decimal MontantTotal { get; set; }
        public ReservationStatus Status { get; set; }
        public string? QRCodeData { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Navigation
        public Customer Customer { get; set; } = null!;
        public ParkingSpot ParkingSpot { get; set; } = null!;
        public Payment? Payment { get; set; }
    }
}