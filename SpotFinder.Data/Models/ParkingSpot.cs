namespace SpotFinder.Data.Models
{
    public class ParkingSpot
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public SpotType Type { get; set; }
        public SpotStatus Status { get; set; }
        public string Etage { get; set; } = "RDC";
        public string? Description { get; set; }
        public decimal TarifHoraire { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Navigation
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}