using Newtonsoft.Json;
using Rango.Business.Enums;

namespace Rango.Business.Models;

public class Dishes
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public Categories? Category { get; set; }
    public string? PhotoUrl { get; set; }
    public Menus? Menu { get; set; }
    public bool IsAvailable { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; } 
    public List<Orders>? Orders { get; set; }

    public Dishes()
    {
        Id = Guid.NewGuid();
        IsAvailable = true;
    }
}