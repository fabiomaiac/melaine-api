using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Melaine.Domain.DTOs;

namespace Melaine.Domain.Interfaces.Services
{
    public interface IZipCodeService
    {
        Task<ZipCodeResult> GetAddressAsync(string zipCode);
    }
}