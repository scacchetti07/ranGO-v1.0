using Rango.Business.DTOs.Products;
using Rango.Business.Enums;

namespace Rango.Business.Models;

public class ProductLimits
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Products? Product { get; set; }
    public decimal MinLimit { get; set; }
    public decimal MaxLimit { get; set; }
    public LimitsContext Context { get; set; }

    public ProductLimits()
    {
        Id = Guid.NewGuid();
        Context = LimitsContext.WEEKEDAYS;
    }

    public ProductLimits(LimitsDto dto, Products product)
    {
        Id = Guid.NewGuid();
        MinLimit = dto.MinValue;
        MaxLimit = dto.MaxValue;
        Context = dto.Context;
        ProductId = product.Id;
        Product = product;
    }
}
