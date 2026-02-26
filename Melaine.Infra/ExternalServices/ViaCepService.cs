using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Melaine.Domain.DTOs;
using Melaine.Domain.Exceptions;
using Melaine.Domain.Interfaces.Services;

namespace Melaine.Infra.ExternalServices;

public class ViaCepService : IZipCodeService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ViaCepService(HttpClient httpClient, IMemoryCache cache)
    {
        _httpClient = httpClient;
        _cache = cache;
    }

    public async Task<ZipCodeResult> GetAddressAsync(string zipCode)
    {
        zipCode = DigitsOnly(zipCode);

        if (zipCode.Length != 8)
            throw new DomainException("CEP deve conter 8 dígitos.", "VALIDATION_ERROR");

        if (zipCode == "00000000")
            throw new DomainException("CEP inválido.", "VALIDATION_ERROR");

        var cacheKey = $"viacep:{zipCode}";
        if (_cache.TryGetValue(cacheKey, out ZipCodeResult? cached) && cached is not null)
            return cached;

        try
        {
            using var response = await _httpClient.GetAsync($"/ws/{zipCode}/json/");

            if (!response.IsSuccessStatusCode)
            {
                throw new DomainException(
                    "Falha ao consultar o serviço de CEP. Tente novamente.",
                    "EXTERNAL_SERVICE_ERROR"
                );
            }

            var content = await response.Content.ReadAsStringAsync();

            var data = JsonSerializer.Deserialize<ViaCepResponse>(content, JsonOptions);

            if (data is null)
                throw new DomainException(
                    "Falha ao consultar o serviço de CEP. Tente novamente.",
                    "EXTERNAL_SERVICE_ERROR"
                );

            if (data.Erro == true)
                throw new DomainException("CEP inválido.", "VALIDATION_ERROR");

            var result = new ZipCodeResult
            {
                Street = data.Logradouro ?? string.Empty,
                District = data.Bairro ?? string.Empty,
                City = data.Localidade ?? string.Empty,
                State = data.Uf ?? string.Empty
            };

            _cache.Set(cacheKey, result, TimeSpan.FromMinutes(5));

            return result;
        }
        catch (TaskCanceledException)
        {
            throw new DomainException(
                "Serviço de CEP indisponível no momento. Tente novamente.",
                "EXTERNAL_SERVICE_ERROR"
            );
        }
        catch (HttpRequestException)
        {
            throw new DomainException(
                "Falha ao consultar o serviço de CEP. Tente novamente.",
                "EXTERNAL_SERVICE_ERROR"
            );
        }
        catch (JsonException)
        {
            throw new DomainException(
                "Falha ao consultar o serviço de CEP. Tente novamente.",
                "EXTERNAL_SERVICE_ERROR"
            );
        }
    }

    private static string DigitsOnly(string value)
        => new string((value ?? string.Empty).Where(char.IsDigit).ToArray());

    private sealed class ViaCepResponse
    {
        public string? Logradouro { get; set; }
        public string? Bairro { get; set; }
        public string? Localidade { get; set; }
        public string? Uf { get; set; }
        public bool? Erro { get; set; }
    }
}