using Newtonsoft.Json;
using Rango.Business.DTOs.Suppliers;
using Rango.Business.Enums;

namespace Rango.Business.Models;

public class Suppliers
{
    public Guid Id { get; internal set; }
    public string? Cnpj { get; set; }
    public string? Email { get; set; }
    public string? LegalName { get; set; }
    public string? DisplayName { get; set; }
    public string? PhoneNumber { get; set; }
    public int Deadline { get; set; }
    public SupplierStatus Status { get; set; }
    public Guid RestaurantId { get; set; }
    public Restaurants? Restaurant { get; set; }
    public bool IsDeleted { get; set; }
    public List<Addresses>? Addresses { get; set; }

    [JsonIgnore]
    public List<Products>? Products { get; set; }
    public Suppliers()
    {
        Id = Guid.NewGuid();
        IsDeleted = false;
    }

    public Suppliers(SuppliersDto dto, Restaurants restaurant, Addresses address)
    {
        Id = Guid.NewGuid();
        Cnpj = dto.Cnpj;
        Email = dto.Email;
        LegalName = dto.LegalName;
        DisplayName = dto.FantasyName;
        PhoneNumber = dto.Phone;
        Deadline = dto.deadline;
        Status = SupplierStatus.AVAILABLE;
        RestaurantId = restaurant.Id;
        Restaurant = restaurant;
        Addresses = [address];
        IsDeleted = false;
    }
}