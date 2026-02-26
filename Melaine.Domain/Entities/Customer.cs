using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;
using Melaine.Domain.Exceptions;

namespace Melaine.Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; } = default!;
        public string Email { get; private set; } = default!;
        public string Phone { get; private set; } = default!;
        public string ZipCode { get; private set; } = default!;
        public string Street { get; private set; } = default!;
        public string Number { get; private set; } = default!;
        public string? Complement { get; private set; }
        public string District { get; private set; } = default!;
        public string City { get; private set; } = default!;
        public string State { get; private set; } = default!;

        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private Customer() { }

        public Customer(
            string name,
            string email,
            string phone,
            string zipCode,
            string number,
            string? complement)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;

            SetName(name);
            SetEmail(email);
            SetPhone(phone);
            SetZipCode(zipCode);
            SetNumber(number);
            SetComplement(complement);
        }

        public void Update(
            string name,
            string email,
            string phone,
            string zipCode,
            string number,
            string? complement)

        {
            SetName(name);
            SetEmail(email);
            SetPhone(phone);
            SetZipCode(zipCode);
            SetNumber(number);
            SetComplement(complement);

            UpdatedAt = DateTime.UtcNow;
        }

        public void SetAddress(
            string street,
            string district,
            string city,
            string state)

        {
            Street = street;
            District = district;
            City = city;

            if (string.IsNullOrWhiteSpace(state) || state.Length != 2)
                throw new DomainException("UF deve conter exatamente 2 caracteres.");

            State = state.ToUpper();
        }

        private void SetName(string name)
        {
            name = name?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Nome é obrigatório.");

            if (name.Length < 3 || name.Length > 120)
                throw new DomainException("Nome deve ter entre 3 e 120 caracteres.");

            Name = name;
        }
        private void SetEmail(string email)
        {
            email = email?.Trim().ToLower() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("Email é obrigatório");

            if (!IsValidEmail(email))
                throw new DomainException("Formato de email inválido.");

            Email = email;
        }
        private void SetPhone(string phone)
        {
            phone = new string(phone.Where(char.IsDigit).ToArray());

            if (phone.Length != 10 && phone.Length != 11)
                throw new DomainException("O telefone deve conter 10 ou 11 dígitos.");

            if (phone.StartsWith("0"))
                throw new DomainException("DDD não pode iniciar com zero.");

            Phone = phone;
        }
        private void SetZipCode(string zipCode)
        {
            zipCode = new string(zipCode.Where(char.IsDigit).ToArray());

            if (zipCode.Length != 8)
                throw new DomainException("Cep deve conter 8 dígitos.");

            ZipCode = zipCode;
        }
        private void SetNumber(string number)
        {
            number = number?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(number))
                throw new DomainException("Número é obrigatório.");

            if (number.Length > 20)
                throw new DomainException("Número deve ter no máximo 20 caracteres.");

            Number = number;
        }
        private void SetComplement(string? complement)
        {
            if (string.IsNullOrWhiteSpace(complement))
            {
                Complement = null;
                return;
            }

            complement = complement.Trim();

            if (complement.Length > 60)
                throw new DomainException("Complemento deve ter no máximo 60 caracteres.");

            Complement = complement;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

    }
}