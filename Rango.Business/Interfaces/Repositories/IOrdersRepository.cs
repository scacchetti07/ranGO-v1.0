using Rango.Business.Enums;
using Rango.Business.Models;

namespace Rango.Business.Interfaces.Repositories;

public interface IOrdersRepository
{
    /// <summary>Pedidos ativos do restaurante (somente leitura) com pratos e garçom.</summary>
    Task<List<Orders>> GetAllByRestaurantAsync(Guid restaurantId);

    /// <summary>Pedido ativo rastreado com pratos e garçom.</summary>
    Task<Orders?> GetByIdAsync(Guid orderId);

    /// <summary>Pedidos ativos rastreados do restaurante em um status.</summary>
    Task<List<Orders>> GetByStatusAsync(Guid restaurantId, OrderStatusEnum status);

    Task Add(Orders order);
    Task Update(Orders order);

    /// <summary>Exclusão lógica (is_deleted = true).</summary>
    Task SoftDelete(IEnumerable<Orders> orders);
}
