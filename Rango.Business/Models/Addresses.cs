using System.ComponentModel.DataAnnotations;
using Rango.Business.DTOs.Adresses;

namespace Rango.Business.Models;

public class Addresses
{
    public Guid Id { get; internal set; }

    [StringLength(8)]
    public string? Cep { get; set; }
    public string? Name { get; set; }
    public string? Neighboorhood { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? Complement { get; set; }

    [StringLength(5)]
    public string? Number { get; set; }

    public List<Suppliers> Suppliers { get; set; } = [];

    public Addresses()
    {
        Id = Guid.NewGuid();
    }

    public Addresses(AddressDto dto)
    {
        Id = Guid.NewGuid();
        Cep = dto.Cep;
        Name = dto.Name;
        Number = dto.Number;
        Neighboorhood = dto.Neighborhood;
        City = dto.City;
        Complement = string.IsNullOrWhiteSpace(dto.Complement) ? null : dto.Complement;
        Country = dto.Country;
    }
}
