using Rango.Business.DTOs;
using Rango.Business.DTOs.Orders;
using Rango.Business.Enums;
using Rango.Business.Helpers;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;
using Rango.Business.Settings;

namespace Rango.Business.Services;

public class OrdersService : IOrdersService
{
    private readonly IOrdersRepository _ordersRepository;
    private readonly IDishesRepository _dishesRepository;
    private readonly IUsersRepository _usersRepository;
    private readonly IDataChangeNotifier _notifier;

    public OrdersService(
        IOrdersRepository ordersRepository,
        IDishesRepository dishesRepository,
        IUsersRepository usersRepository,
        IDataChangeNotifier notifier)
    {
        _notifier = notifier;
        _ordersRepository = ordersRepository;
        _dishesRepository = dishesRepository;
        _usersRepository = usersRepository;
    }

    /// <summary>Próximo status do fluxo; null quando o pedido já está fechado.</summary>
    public static OrderStatusEnum? NextStatus(OrderStatusEnum status) => status switch
    {
        OrderStatusEnum.NEW => OrderStatusEnum.PREPARING,
        OrderStatusEnum.PREPARING => OrderStatusEnum.IN_ATTENDEMENT,
        OrderStatusEnum.IN_ATTENDEMENT => OrderStatusEnum.CLOSED,
        _ => null
    };

    public async Task<ResponseData<List<Orders>>> GetOrders(Guid restaurantId)
    {
        try
        {
            using var _ = await DbGate.EnterAsync();
            var orders = await _ordersRepository.GetAllByRestaurantAsync(restaurantId);
            return ResponseData<List<Orders>>.Success("Pedidos carregados.", orders);
        }
        catch (Exception ex)
        {
            return ResponseData<List<Orders>>.Fail(ServiceErrors.Friendly(ex, "Não foi possível carregar os pedidos."));
        }
    }

    public async Task<ResponseData<Orders>> AddOrder(OrderDto dto)
    {
        try
        {
            using var _ = await DbGate.EnterAsync();

            var (dishes, error) = await ValidateAsync(dto);
            if (error is not null)
                return ResponseData<Orders>.Fail(error);

            var order = new Orders
            {
                TableNumber = NormalizeTable(dto.TableNumber),
                UserId = dto.WaiterId,
                Details = dto.Details?.Trim() ?? string.Empty,
                Dishes = dishes,
                Total = dishes.Sum(d => d.Price),
                Status = OrderStatusEnum.NEW
            };

            await _ordersRepository.Add(order);
            _notifier.Notify(DataArea.Orders);
            return ResponseData<Orders>.Success("Pedido adicionado com sucesso!", order);
        }
        catch (Exception ex)
        {
            return ResponseData<Orders>.Fail(ServiceErrors.Friendly(ex, "Não foi possível salvar o pedido. Tente novamente."));
        }
    }

    public async Task<ResponseData<string>> UpdateOrder(Guid orderId, OrderDto dto)
    {
        try
        {
            using var _ = await DbGate.EnterAsync();

            var order = await _ordersRepository.GetByIdAsync(orderId);
            if (order is null || order.Waiter?.RestaurantId != dto.RestaurantId)
                return ResponseData<string>.Fail("Pedido não encontrado.");
            if (order.Status == OrderStatusEnum.CLOSED)
                return ResponseData<string>.Fail("Pedidos fechados não podem ser editados.");

            var (dishes, error) = await ValidateAsync(dto, order);
            if (error is not null)
                return ResponseData<string>.Fail(error);

            order.TableNumber = NormalizeTable(dto.TableNumber);
            order.UserId = dto.WaiterId;
            order.Details = dto.Details?.Trim() ?? string.Empty;
            order.Dishes ??= [];
            order.Dishes.Clear();
            order.Dishes.AddRange(dishes);
            order.Total = dishes.Sum(d => d.Price);

            await _ordersRepository.Update(order);
            _notifier.Notify(DataArea.Orders);
            return ResponseData<string>.Success("Pedido editado com sucesso!", null);
        }
        catch (Exception ex)
        {
            return ResponseData<string>.Fail(ServiceErrors.Friendly(ex, "Não foi possível editar o pedido. Tente novamente."));
        }
    }

    public async Task<ResponseData<Orders>> AdvanceStatus(Guid orderId, Guid restaurantId)
    {
        try
        {
            using var _ = await DbGate.EnterAsync();

            var order = await _ordersRepository.GetByIdAsync(orderId);
            if (order is null || order.Waiter?.RestaurantId != restaurantId)
                return ResponseData<Orders>.Fail("Pedido não encontrado.");

            var next = NextStatus(order.Status);
            if (next is null)
                return ResponseData<Orders>.Fail("Este pedido já está fechado.");

            order.Status = next.Value;
            await _ordersRepository.Update(order);
            _notifier.Notify(DataArea.Orders);
            return ResponseData<Orders>.Success("Status do pedido atualizado!", order);
        }
        catch (Exception ex)
        {
            return ResponseData<Orders>.Fail(ServiceErrors.Friendly(ex, "Não foi possível atualizar o status do pedido."));
        }
    }

    public async Task<ResponseData<string>> DeleteOrder(Guid orderId, Guid restaurantId)
    {
        try
        {
            using var _ = await DbGate.EnterAsync();

            var order = await _ordersRepository.GetByIdAsync(orderId);
            if (order is null || order.Waiter?.RestaurantId != restaurantId)
                return ResponseData<string>.Fail("Pedido não encontrado.");

            await _ordersRepository.SoftDelete([order]);
            _notifier.Notify(DataArea.Orders);
            return ResponseData<string>.Success("Pedido excluído com sucesso!", null);
        }
        catch (Exception ex)
        {
            return ResponseData<string>.Fail(ServiceErrors.Friendly(ex, "Não foi possível excluir o pedido. Tente novamente."));
        }
    }

    public async Task<ResponseData<string>> DeleteClosedOrders(Guid restaurantId)
    {
        try
        {
            using var _ = await DbGate.EnterAsync();

            var closed = await _ordersRepository.GetByStatusAsync(restaurantId, OrderStatusEnum.CLOSED);
            if (closed.Count == 0)
                return ResponseData<string>.Success("Não há pedidos fechados para excluir.", null);

            await _ordersRepository.SoftDelete(closed);
            _notifier.Notify(DataArea.Orders);
            return ResponseData<string>.Success(
                closed.Count == 1 ? "1 pedido fechado foi excluído." : $"{closed.Count} pedidos fechados foram excluídos.", null);
        }
        catch (Exception ex)
        {
            return ResponseData<string>.Fail(ServiceErrors.Friendly(ex, "Não foi possível excluir os pedidos fechados."));
        }
    }

    #region Helpers

    /// <summary>
    /// Valida mesa, garçom e pratos. Pratos indisponíveis ou removidos do cardápio não entram em pedidos,
    /// exceto os que já estavam no pedido em edição.
    /// </summary>
    private async Task<(List<Dishes> dishes, string? error)> ValidateAsync(OrderDto dto, Orders? editing = null)
    {
        var table = NormalizeTable(dto.TableNumber);
        if (table.Length == 0 || !int.TryParse(table, out var tableNumber) || tableNumber < 1)
            return ([], "O número da mesa deve ser superior a 0.");
        if (table.Length > 3)
            return ([], "O número da mesa deve ter no máximo 3 dígitos.");

        var waiter = await _usersRepository.GetByIdAsync(dto.WaiterId);
        if (waiter is null || waiter.RestaurantId != dto.RestaurantId)
            return ([], "Selecione o garçom responsável pelo pedido.");

        if (dto.DishIds.Count == 0)
            return ([], "Lista de pratos pedidos está vazia!");

        var dishes = await _dishesRepository.GetByIdsAsync(dto.DishIds, dto.RestaurantId, includeDeleted: true);
        if (dishes.Count != dto.DishIds.Distinct().Count())
            return ([], "Um ou mais pratos não existem mais no cardápio.");

        bool AlreadyInOrder(Dishes dish) => editing?.Dishes?.Any(old => old.Id == dish.Id) == true;

        var removed = dishes.FirstOrDefault(d => d.IsDeleted && !AlreadyInOrder(d));
        if (removed is not null)
            return ([], $"O prato \"{removed.Name}\" foi removido do cardápio.");

        var unavailable = dishes.FirstOrDefault(d => !d.IsAvailable && !AlreadyInOrder(d));
        if (unavailable is not null)
            return ([], $"O prato \"{unavailable.Name}\" está indisponível no cardápio.");

        return (dishes, null);
    }

    /// <summary>Guarda só os dígitos sem zeros à esquerda ("05" → "5"), para a busca por mesa ser consistente.</summary>
    private static string NormalizeTable(string? table)
    {
        var digits = new string((table ?? string.Empty).Where(char.IsDigit).ToArray()).TrimStart('0');
        return digits;
    }

    #endregion
}
