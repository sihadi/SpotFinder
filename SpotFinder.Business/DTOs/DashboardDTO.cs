namespace SpotFinder.Business.DTOs
{
    public class DashboardDTO
    {
        public int TotalPlaces { get; set; }
        public int PlacesDisponibles { get; set; }
        public int PlacesOccupees { get; set; }
        public int PlacesReservees { get; set; }
        public int PlacesOccupeesReelles { get; set; }
        public int ReservationsActives { get; set; }
        public decimal RevenuTotal { get; set; }
        public decimal RevenuAujourdhui { get; set; }
        public Dictionary<string, int> PlacesParType { get; set; } = new();
        public double TauxOccupation { get; set; }
    }
}