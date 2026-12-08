using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Services
{
    // Service des clients : CustomerController → CustomerService → IGenericRepository<...> → RentalDbContext
    public class CustomerService : ICustomerService
    {
        private readonly IGenericRepository<Customer> _customers;
        private readonly IGenericRepository<MembershipType> _memberships;

        public CustomerService(
            IGenericRepository<Customer> customers,
            IGenericRepository<MembershipType> memberships)
        {
            _customers = customers;
            _memberships = memberships;
        }

        // Clients avec leur type d'abonnement (Include), triés par nom
        public Task<List<Customer>> GetAllAsync()
        {
            var query = _customers.Query()
                .AsNoTracking()
                .Include(c => c.MembershipType)
                .OrderBy(c => c.Name);

            // TP3 : afficher le SQL généré
            Console.WriteLine(query.ToQueryString());

            return query.ToListAsync();
        }

        public Task<List<MembershipType>> GetMembershipsAsync() =>
            _memberships.Query()
                .AsNoTracking()
                .OrderBy(m => m.Id)
                .ToListAsync();

        public async Task CreateAsync(Customer customer)
        {
            await _customers.AddAsync(customer);
            await _customers.SaveChangesAsync();
        }
    }
}
