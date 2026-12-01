using Newtonsoft.Json;
using Rango.Business.DTOs.Products;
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
    public decimal Total { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Guid RestaurantId { get; set; }

    [JsonIgnore]
    public Restaurants? Restaurant { get; set; }

    [JsonIgnore]
    public List<Suppliers>? Suppliers { get; set; }

    public List<ProductLimits>? Limits { get; set; }

    public Products()
    {
        Id = Guid.NewGuid();
    }

    public Products(ProductDto dto, Restaurants restaurant, Suppliers? supplier = null)
    {
        Id = Guid.NewGuid();
        Gtin = dto.Gtin;
        Name = dto.Name;
        Description = dto.Description;
        Price = dto.Price;
        Measure = dto.Measure;
        Validity = dto.Validity;
        Total = dto.Quantity;
        IsDeleted = false;
        CreatedAt = DateTime.Now;
        UpdatedAt = CreatedAt;
        RestaurantId = restaurant.Id;
        Restaurant = restaurant;
        Suppliers = supplier is null ? [] : [supplier];
        Limits = dto.Limits.Select(limit => new ProductLimits(limit, this)).ToList();
    }
}
