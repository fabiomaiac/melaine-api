using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Melaine.Domain.DTOs
{
    public class CreateCustomerRequest
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string ZipCode { get; set; } = default!;
        public string Number { get; set; } = default!;
        public string? Complement { get; set; }
    }
}