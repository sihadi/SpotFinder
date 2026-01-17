using SpotFinder.Data.Models;

namespace SpotFinder.Data.Repositories
{
    public interface IParkingSpotRepository : IRepository<ParkingSpot>
    {
        Task<IEnumerable<ParkingSpot>> GetAvailableSpotsAsync();
        Task<IEnumerable<ParkingSpot>> GetSpotsByTypeAsync(SpotType type);
        Task<bool> IsSpotAvailableAsync(int spotId, DateTime dateDebut, DateTime dateFin);
    }
}