namespace Rango.Business.Models;

public class Dishes
{
    public Guid Id { get; set; }
    public Guid MenuId { get; set; }
    public Menus? Menu { get; set; }
    public string? Name { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public Guid CategoryId { get; set; }
    public Categories? Category { get; set; }

    /// <summary>Chave da foto no armazenamento (ex.: "dishes/{guid}.jpg"), não a URL completa.</summary>
    public string? PhotoUrl { get; set; }
    public bool IsAvailable { get; set; }

    /// <summary>Exclusão lógica: o prato some do cardápio, mas continua no histórico dos pedidos.</summary>
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public List<Orders>? Orders { get; set; }
    public List<DishProducts>? Ingredients { get; set; }

    public Dishes()
    {
        Id = Guid.NewGuid();
        IsAvailable = true;
    }
}
