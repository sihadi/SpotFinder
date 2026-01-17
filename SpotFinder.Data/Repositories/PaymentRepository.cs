using Microsoft.EntityFrameworkCore;
using SpotFinder.Data.Data;
using SpotFinder.Data.Models;

namespace SpotFinder.Data.Repositories
{
    public class PaymentRepository : Repository<Payment>, IPaymentRepository
    {
        public PaymentRepository(SpotFinderContext context) : base(context)
        {
        }

        public async Task<Payment?> GetByReservationIdAsync(int reservationId)
        {
            return await _dbSet
                .Include(p => p.Reservation)
                .FirstOrDefaultAsync(p => p.ReservationId == reservationId);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(PaymentStatus status)
        {
            return await _dbSet
                .Include(p => p.Reservation)
                .ThenInclude(r => r.Customer)
                .Where(p => p.Status == status)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            return await _dbSet
                .Where(p => p.Status == PaymentStatus.Valide)
                .SumAsync(p => p.Montant);
        }
    }
}