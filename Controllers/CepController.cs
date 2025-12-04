using CepApi.Models;
using CepApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.ConstrainedExecution;

namespace CepApi.Controllers;

[ApiController]
[Route("[controller]")]
public class CepController : ControllerBase
{
    private readonly ICepService _cepService;
    private readonly ILogger<CepController> _logger;

    public CepController(ICepService cepService, ILogger<CepController> logger)
    {
        _cepService = cepService;
        _logger = logger;
    }

    [HttpGet("Buscar Endereço")]
    public async Task<IActionResult> BuscarCep(string cep)
    {
        _logger.LogInformation("Requisição recebida para CEP: {cep}", cep);

        var result = await _cepService.BuscarCepAsync(cep);

        if (result == null)
        {
            _logger.LogWarning("CEP inválido ou não encontrado: {cep}", cep);
            return NotFound(new { error = "CEP inválido ou não encontrado" });
        }

        //Mapeamento DTO
        var dto = new CepResponseDto
        {
            Cep = result.Cep,
            Logradouro = result.Logradouro,
            Bairro = result.Bairro,
            Cidade = result.Cidade,
            Estado = result.Estado,
            Ddd    = result.Ddd
        };

        return Ok(dto);
    }

    [HttpGet("Buscar CEP")]
    public async Task<IActionResult> BuscarPorEndereco(
    [FromQuery] string estado,
    [FromQuery] string cidade,
    [FromQuery] string logradouro)
    {
        _logger.LogInformation("Requisição recebida do endereço: {logradouro}, {cidade}-{estado}", logradouro, cidade, estado);

        var result = await _cepService.BuscarCepPorEnderecoAsync(estado, cidade, logradouro);

        if (result == null || result.Count == 0)
        {
            _logger.LogWarning("Endereço inválido ou não encontrado: {logradouro}, {cidade}-{estado}", logradouro, cidade, estado);
            return NotFound(new { error = "Endereço inválido ou não encontrado" });
        }
        return Ok(result);
    }
}
