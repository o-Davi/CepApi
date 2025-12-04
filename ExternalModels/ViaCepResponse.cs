using System.Text.Json.Serialization;

namespace CepApi.Models;


public class ViaCepResponse
{
    [JsonPropertyName("cep")]
    public string Cep { get; set; } = "";

    [JsonPropertyName("logradouro")]
    public string Logradouro { get; set; } = "";

    [JsonPropertyName("bairro")]
    public string Bairro { get; set; } = "";

    [JsonPropertyName("localidade")]
    public string Cidade { get; set; } = "";

    [JsonPropertyName("uf")]
    public string Estado { get; set; } = "";

    [JsonPropertyName("ddd")]
    public string Ddd { get; set; } = "";

    [JsonPropertyName("erro")]
    public bool Erro { get; set; }
}