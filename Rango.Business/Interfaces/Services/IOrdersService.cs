using Rango.Business.DTOs;
using Rango.Business.DTOs.Orders;
using Rango.Business.Models;

namespace Rango.Business.Interfaces.Services;

public interface IOrdersService
{
    /// <summary>Pedidos do restaurante com pratos e garçom.</summary>
    Task<ResponseData<List<Orders>>> GetOrders(Guid restaurantId);

    Task<ResponseData<Orders>> AddOrder(OrderDto dto);

    /// <summary>Edita mesa, garçom, pratos e detalhes. O status é mantido.</summary>
    Task<ResponseData<string>> UpdateOrder(Guid orderId, OrderDto dto);

    /// <summary>Avança o status: Novo → Preparando → Em atendimento → Fechado.</summary>
    Task<ResponseData<Orders>> AdvanceStatus(Guid orderId, Guid restaurantId);

    Task<ResponseData<string>> DeleteOrder(Guid orderId, Guid restaurantId);

    /// <summary>Exclui todos os pedidos fechados do restaurante.</summary>
    Task<ResponseData<string>> DeleteClosedOrders(Guid restaurantId);
}
