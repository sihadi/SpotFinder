using Microsoft.EntityFrameworkCore;
using SpotFinder.Data.Data;
using SpotFinder.Data.Models;

namespace SpotFinder.Data.Repositories
{
    public class ReservationRepository : Repository<Reservation>, IReservationRepository
    {
        public ReservationRepository(SpotFinderContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Reservation>> GetActiveReservationsAsync()
        {
            return await _dbSet
                .Include(r => r.Customer)
                .Include(r => r.ParkingSpot)
                .Include(r => r.Payment)
                .Where(r => r.Status == ReservationStatus.Active)
                .OrderByDescending(r => r.DateCreation)
                .ToListAsync();
        }

        public async Task<Reservation?> GetReservationWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(r => r.Customer)
                .Include(r => r.ParkingSpot)
                .Include(r => r.Payment)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<Reservation>> GetCustomerReservationsAsync(int customerId)
        {
            return await _dbSet
                .Include(r => r.ParkingSpot)
                .Include(r => r.Payment)
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.DateCreation)
                .ToListAsync();
        }
    }
}