using Newtonsoft.Json;
using Rango.Business.Enums;

namespace Rango.Business.Models;

public class DishProducts
{
    public Guid Id { get; internal set; }
    public double Quantity { get; set; }
    public MeasureUnity Measure { get; set; }

    [JsonIgnore]
    public required Dishes Dish { get; set; }
    
    [JsonIgnore]
    public required Products Product { get; set; }

    public DishProducts()
    {
        Id = Guid.NewGuid();
    }
}
