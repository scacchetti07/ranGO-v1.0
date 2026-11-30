using Rango.Business.Models;

namespace Rango.Business.DTOs.Adresses;

public record FullAddressDto(
    Guid Id,
    string Cep,
    string Name,
    string Number,
    string Neighboorhood,
    string City,
    string Country,
    string? Complement)
{
    public static FullAddressDto FromModel(Addresses address) => new(
        address.Id,
        address.Cep ?? string.Empty,
        address.Name ?? string.Empty,
        address.Number ?? string.Empty,
        address.Neighboorhood ?? string.Empty,
        address.City ?? string.Empty,
        address.Country ?? string.Empty,
        address.Complement);
}
