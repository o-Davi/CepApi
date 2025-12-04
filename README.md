# CepApi — API de Consulta de Endereços e CEP's

A **CepApi** é uma API REST desenvolvida em **.NET 8**, com o objetivo de consultar endereços brasileiros utilizando o serviço ViaCEP.  
Ela fornece dois endpoint simples onde o usuário informa um CEP e recebe os dados completos do endereço, ou o caminho inverso, informando o endereço e recebendo o CEP.

---

## Tecnologias utilizadas

- **.NET 8 (SDK e Runtime)**
- **ASP.NET Core Minimal API**
- **Swagger / OpenAPI (Swashbuckle)**
- **HttpClient**
- **C# 12**

---

## Pré-requisitos obrigatórios



- **.NET 8 SDK**: https://dotnet.microsoft.com/download/dotnet/8.0


- Um editor de código (Recomendado: Visual Studio)
  
---
## Como rodar a API

1. Abra a solução `CepApi.sln` na sua IDE de preferência
2. Rode o código (**F5** no caso do Visual Studio)
3. A API abrirá automaticamente no Swagger:
  ```https://localhost:7089/swagger```
---
## Exemplo de requisição

- ***GET /cep/{Buscar Endereço}***
```
30140071
```

- ***Resposta:***
```
{
  "cep": "30140-071",
  "logradouro": "Rua dos Aimorés",
  "bairro": "Boa Viagem",
  "cidade": "Belo Horizonte",
  "estado": "MG",
  "ddd": "31"
}
```
---
## Logging Estruturado

Foram implementados logs básicos para:

- Consultas realizadas
```
_logger.LogInformation("Requisição recebida para CEP: {cep}", cep);
_logger.LogInformation("Requisição recebida do endereço: {logradouro}, {cidade}-{estado}", logradouro, cidade, estado);
```
- Erros de CEP ou endereços inválidos ou inexistentes
```
_logger.LogWarning("CEP inválido ou não encontrado: {cep}", cep);
_logger.LogWarning("Endereço inválido ou não encontrado: {logradouro}, {cidade}-{estado}", logradouro, cidade, estado);
```

