using Newtonsoft.Json;
using Rango.Business.Enums;

namespace Rango.Business.Models;

public class Products
{
    public Guid Id { get; internal set; }
    public string? Gtin { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public MeasureUnity Measure { get; set; }
    public DateOnly Validity { get; set; }
    public double Total { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    [JsonIgnore]
    public Restaurants? Restaurant { get; set; }

    [JsonIgnore]
    public List<Suppliers>? Suppliers { get; set; }

    public List<ProductLimits>? Limits { get; set; } 

    public Products()
    {
        Id = Guid.NewGuid();
    }
}