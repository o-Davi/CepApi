using CepApi.Models;
using CepApi.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace CepApi.Services;

public class CepService : ICepService
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CepService> _logger;

    public CepService(
        IHttpClientFactory httpFactory,
        IMemoryCache cache,
        ILogger<CepService> logger)
    {
        _httpFactory = httpFactory;
        _cache = cache;
        _logger = logger;
    }

    public async Task<ViaCepResponse?> BuscarCepAsync(string cep)
    {
        cep = cep.Trim().Replace("-", "");

        if (cep.Length != 8 || !cep.All(char.IsDigit))
            return null;

        if (_cache.TryGetValue(cep, out ViaCepResponse? cached))
            return cached;

        var client = _httpFactory.CreateClient("viacep");
        var response = await client.GetAsync($"{cep}/json/");

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ViaCepResponse>(json);

        if (result?.Erro == true)
            return null;

        _cache.Set(cep, result, TimeSpan.FromMinutes(60));

        return result;
    }

    public async Task<List<ViaCepResponse>?> BuscarCepPorEnderecoAsync(string uf, string cidade, string logradouro)
    {
        if (string.IsNullOrWhiteSpace(uf) ||
            string.IsNullOrWhiteSpace(cidade) ||
            string.IsNullOrWhiteSpace(logradouro))
        {
            return null;
        }

        var client = _httpFactory.CreateClient("viacep");

        var url = $"{uf}/{cidade}/{logradouro}/json/";

        try
        {
            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            var content = await response.Content.ReadAsStringAsync();

            var results = JsonSerializer.Deserialize<List<ViaCepResponse>>(content);

            return results;
        }
        catch
        {
            return null;
        }
    }
}
