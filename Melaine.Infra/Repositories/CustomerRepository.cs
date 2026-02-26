using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Melaine.Domain.Entities;
using Melaine.Domain.Interfaces.Repositories;
using Melaine.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Melaine.Infra.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {

        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Customers
                .AnyAsync(c => c.Email == email);
        }

        public async Task<bool> ExistsByPhoneAsync(string phone)
        {
            return await _context.Customers
                .AnyAsync(c => c.Phone == phone);
        }

        public async Task<Customer?> GetByIdAsync(Guid id)
        {
            return await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<(IEnumerable<Customer> Items, int TotalItems)> GetPagedAsync(
          int page,
          int pageSize,
          string? query,
          string? state,
          string? city)
        {
            var customersQuery = _context.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                var q = query.Trim().ToLower();

                customersQuery = customersQuery.Where(c =>
                    c.Name.ToLower().Contains(q) ||
                    c.Email.ToLower().Contains(q));
            }

            if (!string.IsNullOrWhiteSpace(state))
            {
                var uf = state.Trim().ToUpper();
                customersQuery = customersQuery.Where(c => c.State == uf);
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                var cityFilter = city.Trim().ToLower();
                customersQuery = customersQuery.Where(c => c.City.ToLower().Contains(cityFilter));
            }

            var totalItems = await customersQuery.CountAsync();

            var items = await customersQuery
                .OrderByDescending(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();

            return (items, totalItems);
        }

        public async Task UpdateAsync(Customer customer)
        {
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Customer customer)
        {
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }
    }
}