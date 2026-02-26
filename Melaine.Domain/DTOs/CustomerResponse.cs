using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Melaine.Domain.DTOs
{
    public class CustomerResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string ZipCode { get; set; } = default!;
        public string Street { get; set; } = default!;
        public string Number { get; set; } = default!;
        public string? Complement { get; set; }
        public string District { get; set; } = default!;
        public string City { get; set; } = default!;
        public string State { get; set; } = default!;

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}