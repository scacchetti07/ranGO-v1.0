using Newtonsoft.Json;

namespace Rango.Business.Models;

public class Menus
{
    public Guid Id { get; set; }
    public string? Name { get; set; }

    [JsonIgnore]
    public required Restaurants Restaurant { get; set; }

    public Menus()
    {
        Id = Guid.NewGuid();
    }
}
