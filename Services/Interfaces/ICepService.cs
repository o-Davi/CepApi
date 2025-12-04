using CepApi.Models;

namespace CepApi.Services.Interfaces;

public interface ICepService
{
    Task<ViaCepResponse?> BuscarCepAsync(string cep);
    Task<List<ViaCepResponse>?> BuscarCepPorEnderecoAsync(string uf, string cidade, string logradouro);
}
