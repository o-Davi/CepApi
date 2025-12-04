using CepApi.Models;

namespace CepApi.Extensions;

public static class ViaCepExtensions
{
    public static CepResponseDto ToDto(this ViaCepResponse model)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        return new CepResponseDto
        {
            Cep = model.Cep,
            Logradouro = model.Logradouro,
            Bairro = model.Bairro,
            Cidade = model.Cidade,
            Estado = model.Estado,
            Ddd = model.Ddd
        };
    }
}
