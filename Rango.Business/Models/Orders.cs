using Rango.Business.Enums;

namespace Rango.Business.Models;

public class Orders
{
    public Guid Id { get; set; }
    public string? TableNumber { get; set; }

    /// <summary>Garçom responsável (usuário do restaurante).</summary>
    public Guid UserId { get; set; }
    public Users? Waiter { get; set; }
    public string Details { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public OrderStatusEnum Status { get; set; }

    /// <summary>Exclusão lógica: o pedido deixa de ser listado, mas permanece no banco.</summary>
    public bool IsDeleted { get; set; }
    public List<Dishes>? Dishes { get; set; }

    public Orders()
    {
        Id = Guid.NewGuid();
        Status = OrderStatusEnum.NEW;
    }
}
