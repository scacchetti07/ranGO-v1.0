using Newtonsoft.Json;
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
}