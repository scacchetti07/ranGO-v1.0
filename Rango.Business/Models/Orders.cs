using Newtonsoft.Json;
using Rango.Business.Enums;

namespace Rango.Business.Models;

public class Orders
{
    public Guid Id { get;  set; }
    public string? TableNumber { get; set; }
    public List<Dishes>? Dishes { get; set; }
    public Users? Waiter { get; set; }
    public string? Details { get; set; }
    public OrderStatusEnum Status { get; set; }
}