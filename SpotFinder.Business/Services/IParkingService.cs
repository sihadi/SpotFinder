using SpotFinder.Business.DTOs;
using SpotFinder.Data.Models;

namespace SpotFinder.Business.Services
{
    public interface IParkingService
    {
        Task<DashboardDTO> GetDashboardDataAsync();
        Task<IEnumerable<ParkingSpot>> GetAvailableSpotsAsync();
        Task<IEnumerable<ParkingSpot>> GetAllSpotsAsync();
        Task<ReservationDetailsDTO> CreateReservationAsync(CreateReservationDTO dto);
        Task<ReservationDetailsDTO?> GetReservationDetailsAsync(int id);
        Task<IEnumerable<ReservationDetailsDTO>> GetActiveReservationsAsync();
        Task<decimal> CalculatePriceAsync(int spotId, DateTime dateDebut, DateTime dateFin);
        Task CancelReservationAsync(int reservationId);
    }
}