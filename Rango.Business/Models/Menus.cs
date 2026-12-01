using Newtonsoft.Json;

namespace Rango.Business.Models;

/// <summary>Cardápio do restaurante (um por restaurante).</summary>
public class Menus
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public Guid RestaurantId { get; set; }

    [JsonIgnore]
    public Restaurants? Restaurant { get; set; }

    [JsonIgnore]
    public List<Dishes>? Dishes { get; set; }

    public Menus()
    {
        Id = Guid.NewGuid();
    }
}
