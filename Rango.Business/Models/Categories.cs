namespace Rango.Business.Models;

/// <summary>Categoria de pratos do cardápio (compartilhada entre os restaurantes).</summary>
public class Categories
{
    public Guid Id { get; internal set; }
    public string? Name { get; set; }
    public DateTime CreatedAt { get; set; }

    public Categories()
    {
        Id = Guid.NewGuid();
    }

    public Categories(string name) : this()
    {
        Name = name;
        CreatedAt = DateTime.Now;
    }
}
