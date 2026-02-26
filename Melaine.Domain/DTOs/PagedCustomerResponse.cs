using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Melaine.Domain.DTOs
{
    public class PagedCustomerResponse
    {
        public IEnumerable<CustomerResponse> Items { get; set; } = new List<CustomerResponse>();
        public PaginationMetadata Pagination { get; set; } = default!;
    }
}