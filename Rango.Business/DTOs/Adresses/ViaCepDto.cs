using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Rango.Business.DTOs.Adresses;

public record ViaCepDto(
    [property: JsonPropertyName("cep")] string Cep,
    [property: JsonPropertyName("logradouro")] string Street,
    [property: JsonPropertyName("complemento")] string Complement,
    [property: JsonPropertyName("bairro")] string Neighborhood,
    [property: JsonPropertyName("localidade")] string City,
    [property: JsonPropertyName("uf")] string State);
