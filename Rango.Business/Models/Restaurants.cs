namespace Rango.Business.Models;

public class Restaurants
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<Users>? Users { get; set; }
    public List<Products>? Products { get; set; }
    public List<Menus>? Menus { get; set; }
}
