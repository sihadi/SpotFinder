using Microsoft.EntityFrameworkCore;
using SpotFinder.Data.Data;
using SpotFinder.Data.Models;

namespace SpotFinder.Data.Repositories
{
    public class ParkingSpotRepository : Repository<ParkingSpot>, IParkingSpotRepository
    {
        public ParkingSpotRepository(SpotFinderContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ParkingSpot>> GetAvailableSpotsAsync()
        {
            return await _dbSet
                .Where(s => s.Status == SpotStatus.Disponible)
                .OrderBy(s => s.Type)
                .ThenBy(s => s.Numero)
                .ToListAsync();
        }

        public async Task<IEnumerable<ParkingSpot>> GetSpotsByTypeAsync(SpotType type)
        {
            return await _dbSet
                .Where(s => s.Type == type)
                .OrderBy(s => s.Numero)
                .ToListAsync();
        }

        public async Task<bool> IsSpotAvailableAsync(int spotId, DateTime dateDebut, DateTime dateFin)
        {
            var spot = await _dbSet
                .Include(s => s.Reservations)
                .FirstOrDefaultAsync(s => s.Id == spotId);

            if (spot == null || spot.Status != SpotStatus.Disponible)
                return false;

            var overlappingReservations = spot.Reservations
                .Where(r => r.Status == ReservationStatus.Active &&
                           ((dateDebut >= r.DateDebut && dateDebut < r.DateFin) ||
                            (dateFin > r.DateDebut && dateFin <= r.DateFin) ||
                            (dateDebut <= r.DateDebut && dateFin >= r.DateFin)))
                .Any();

            return !overlappingReservations;
        }
    }
}