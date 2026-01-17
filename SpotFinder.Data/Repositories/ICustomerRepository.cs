using SpotFinder.Data.Models;

namespace SpotFinder.Data.Repositories
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<Customer?> GetByEmailAsync(string email);
        Task<IEnumerable<Customer>> SearchByNameAsync(string searchTerm);
    }
}