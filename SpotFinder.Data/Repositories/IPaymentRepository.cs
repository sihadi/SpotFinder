using SpotFinder.Data.Models;

namespace SpotFinder.Data.Repositories
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<Payment?> GetByReservationIdAsync(int reservationId);
        Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(PaymentStatus status);
        Task<decimal> GetTotalRevenueAsync();
    }
}