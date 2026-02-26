using Melaine.Domain.DTOs;
using Melaine.Domain.Entities;
using Melaine.Domain.Exceptions;
using Melaine.Domain.Interfaces.Repositories;
using Melaine.Domain.Interfaces.Services;

namespace Melaine.Service.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;
    private readonly IZipCodeService _zipCodeService;

    public CustomerService(ICustomerRepository repository, IZipCodeService zipCodeService)
    {
        _repository = repository;
        _zipCodeService = zipCodeService;
    }

    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            throw new DomainException("Email é obrigatório.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.Phone))
            throw new DomainException("Telefone é obrigatório.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.ZipCode))
            throw new DomainException("CEP é obrigatório.", "VALIDATION_ERROR");

        if (await _repository.ExistsByEmailAsync(request.Email.Trim().ToLower()))
            throw new DomainException("Email já cadastrado.", "CONFLICT");

        var normalizedPhone = new string(request.Phone.Where(char.IsDigit).ToArray());
        if (await _repository.ExistsByPhoneAsync(normalizedPhone))
            throw new DomainException("Telefone já cadastrado.", "CONFLICT");

        var customer = new Customer(
            request.Name,
            request.Email,
            request.Phone,
            request.ZipCode,
            request.Number,
            request.Complement
        );

        var address = await _zipCodeService.GetAddressAsync(request.ZipCode);
        customer.SetAddress(address.Street, address.District, address.City, address.State);

        await _repository.AddAsync(customer);

        return MapToResponse(customer);
    }

    public async Task<CustomerResponse?> GetByIdAsync(Guid id)
    {
        var customer = await _repository.GetByIdAsync(id);
        return customer is null ? null : MapToResponse(customer);
    }

    public async Task<CustomerResponse> UpdateAsync(Guid id, UpdateCustomerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            throw new DomainException("Email é obrigatório.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.Phone))
            throw new DomainException("Telefone é obrigatório.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.ZipCode))
            throw new DomainException("CEP é obrigatório.", "VALIDATION_ERROR");

        var customer = await _repository.GetByIdAsync(id);

        if (customer is null)
            throw new DomainException("Cliente não encontrado.", "NOT_FOUND");

        var email = request.Email.Trim().ToLower();
        var phone = new string(request.Phone.Where(char.IsDigit).ToArray());
        var zipCode = new string(request.ZipCode.Where(char.IsDigit).ToArray());

        if (!string.Equals(customer.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            if (await _repository.ExistsByEmailAsync(email))
                throw new DomainException("Email já cadastrado.", "CONFLICT");
        }

        if (customer.Phone != phone)
        {
            if (await _repository.ExistsByPhoneAsync(phone))
                throw new DomainException("Telefone já cadastrado.", "CONFLICT");
        }

        if (customer.ZipCode != zipCode)
        {
            var address = await _zipCodeService.GetAddressAsync(zipCode);
            customer.SetAddress(address.Street, address.District, address.City, address.State);
        }

        customer.Update(
            request.Name,
            email,
            phone,
            zipCode,
            request.Number,
            request.Complement
        );

        await _repository.UpdateAsync(customer);

        return MapToResponse(customer);
    }

    public async Task<PagedCustomerResponse> GetPagedAsync(
        int page,
        int pageSize,
        string? query,
        string? state,
        string? city)
    {
        if (page < 1)
            throw new DomainException("Página deve ser maior ou igual a 1.", "VALIDATION_ERROR");

        if (pageSize < 1 || pageSize > 50)
            throw new DomainException("Tamanho da página deve estar entre 1 e 50.", "VALIDATION_ERROR");

        var result = await _repository.GetPagedAsync(page, pageSize, query, state, city);

        var totalPages = (int)Math.Ceiling(result.TotalItems / (double)pageSize);

        return new PagedCustomerResponse
        {
            Items = result.Items.Select(MapToResponse).ToList(),
            Pagination = new PaginationMetadata
            {
                Page = page,
                PageSize = pageSize,
                TotalItems = result.TotalItems,
                TotalPages = totalPages
            }
        };
    }

    private static CustomerResponse MapToResponse(Customer customer)
    {
        return new CustomerResponse
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            ZipCode = customer.ZipCode,
            Street = customer.Street,
            Number = customer.Number,
            Complement = customer.Complement,
            District = customer.District,
            City = customer.City,
            State = customer.State,
            CreatedAt = customer.CreatedAt,
            UpdatedAt = customer.UpdatedAt
        };
    }

    public async Task DeleteAsync(Guid id)
    {
        var customer = await _repository.GetByIdAsync(id);

        if (customer is null)
            throw new DomainException("Cliente não encontrado.", "NOT_FOUND");

        await _repository.DeleteAsync(customer);
    }
}