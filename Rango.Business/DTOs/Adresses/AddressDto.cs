namespace Rango.Business.DTOs.Adresses;

public record AddressDto(
    string Cep,
    string Name,
    string Number,
    string Neighborhood,
    string City,
    string? Complement = null,
    string Country = "BR")
{

}
