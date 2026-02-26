using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Melaine.Domain.DTOs
{
    public class ZipCodeResult
    {
        public string Street { get; set; } = default!;
        public string District { get; set; } = default!;
        public string City { get; set; } = default!;
        public string State { get; set; } = default!;
    }
}
