using Newtonsoft.Json;
using Rango.Business.Enums;

namespace Rango.Business.Models;

/// <summary>Ingrediente do prato: produto do estoque usado na receita.</summary>
public class DishProducts
{
    public Guid Id { get; internal set; }
    public Guid DishId { get; set; }
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public MeasureUnity Measure { get; set; }

    [JsonIgnore]
    public Dishes? Dish { get; set; }

    [JsonIgnore]
    public Products? Product { get; set; }

    public DishProducts()
    {
        Id = Guid.NewGuid();
    }
}
