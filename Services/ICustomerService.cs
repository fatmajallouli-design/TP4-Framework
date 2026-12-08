using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Services
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetAllAsync();
        Task<List<MembershipType>> GetMembershipsAsync();
        Task CreateAsync(Customer customer);
    }
}
