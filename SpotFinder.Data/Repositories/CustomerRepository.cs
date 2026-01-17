using Microsoft.EntityFrameworkCore;
using SpotFinder.Data.Data;
using SpotFinder.Data.Models;

namespace SpotFinder.Data.Repositories
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository
    {
        public CustomerRepository(SpotFinderContext context) : base(context)
        {
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .Include(c => c.Reservations)
                .FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<IEnumerable<Customer>> SearchByNameAsync(string searchTerm)
        {
            return await _dbSet
                .Where(c => c.Nom.Contains(searchTerm) || c.Prenom.Contains(searchTerm))
                .OrderBy(c => c.Nom)
                .ToListAsync();
        }
    }
}