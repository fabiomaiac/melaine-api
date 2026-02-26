using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Melaine.Domain.DTOs;

namespace Melaine.Domain.Interfaces.Services
{
    public interface ICustomerService
    {
        Task<CustomerResponse> CreateAsync(CreateCustomerRequest request);
        Task<CustomerResponse> UpdateAsync(Guid id, UpdateCustomerRequest request);
        Task<CustomerResponse?> GetByIdAsync(Guid id);
        Task<PagedCustomerResponse> GetPagedAsync(
            int page,
            int pageSize,
            string? query,
            string? state,
            string? city);
        Task DeleteAsync(Guid id);
    }
}