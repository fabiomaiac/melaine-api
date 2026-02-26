using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Melaine.Domain.Entities;

namespace Melaine.Domain.Interfaces.Repositories
{
    public interface ICustomerRepository
    {
        Task AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task<Customer?> GetByIdAsync(Guid id);
        Task<bool> ExistsByEmailAsync(string email);
        Task<bool> ExistsByPhoneAsync(string phone);
        Task<(IEnumerable<Customer> Items, int TotalItems)> GetPagedAsync(
            int page,
            int pageSize,
            string? query,
            string? state,
            string? city);
        Task DeleteAsync(Customer customer);
    }
}