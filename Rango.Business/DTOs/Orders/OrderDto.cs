namespace Rango.Business.DTOs.Orders;

/// <summary>Dados do pedido vindos da tela de cadastro/edição.</summary>
public record OrderDto(
    string TableNumber,
    Guid WaiterId,
    List<Guid> DishIds,
    string? Details,
    Guid RestaurantId)
{
}
