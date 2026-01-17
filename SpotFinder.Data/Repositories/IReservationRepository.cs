using SpotFinder.Data.Models;

namespace SpotFinder.Data.Repositories
{
    public interface IReservationRepository : IRepository<Reservation>
    {
        Task<IEnumerable<Reservation>> GetActiveReservationsAsync();
        Task<Reservation?> GetReservationWithDetailsAsync(int id);
        Task<IEnumerable<Reservation>> GetCustomerReservationsAsync(int customerId);
    }
}