namespace Rango.Business.DTOs.Suppliers;

/// <summary>Dados retornados pela consulta de CNPJ (ReceitaWS), já normalizados (CEP e telefone só com dígitos).</summary>
public record CnpjInfoDto(
    string LegalName,
    string FantasyName,
    string Cep,
    string Street,
    string Number,
    string Phone,
    string Email)
{
}
