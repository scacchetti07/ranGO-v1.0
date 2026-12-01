using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Rango.App.Helpers;
using Rango.App.Services;
using Rango.Business.DTOs;
using Rango.Business.Enums;
using Rango.Business.Helpers;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;

namespace Rango.App.ViewModels;

/// <summary>Tela de pedidos: lista por status, busca por mesa/ID e avanço de status.</summary>
public partial class OrderHomeViewModel : ViewModelBase
{
    private readonly IOrdersService _ordersService;
    private readonly IUserSession _session;
    private List<Orders> _orders = [];

    /// <summary>Cards exibidos (já filtrados).</summary>
    public ObservableCollection<OrderCardItem> Items { get; } = [];

    /// <summary>Aba selecionada; null = Todos.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsClosedFilter))]
    private OrderStatusEnum? _statusFilter;

    /// <summary>Busca: só dígitos procura pela mesa; texto procura pelo código do pedido (PD-A1B2C3).</summary>
    [ObservableProperty]
    private string? _searchText;

    /// <summary>Nenhum pedido no filtro/busca atual: mostra o estado vazio.</summary>
    [ObservableProperty]
    private bool _isEmpty;

    [ObservableProperty]
    private string _emptyTitle = "Nenhum pedido por aqui";

    [ObservableProperty]
    private string _emptyDescription = string.Empty;

    /// <summary>Aba "Fechados": exibe o botão de excluir pedidos concluídos.</summary>
    public bool IsClosedFilter => StatusFilter == OrderStatusEnum.CLOSED;

    public OrderHomeViewModel(IOrdersService ordersService, IUserSession session)
    {
        _ordersService = ordersService;
        _session = session;
    }

    partial void OnStatusFilterChanged(OrderStatusEnum? value) => RefreshItems();

    partial void OnSearchTextChanged(string? value) => RefreshItems();

    public async Task LoadAsync()
    {
        var response = await _ordersService.GetOrders(_session.RestaurantId);
        _orders = response.isValid ? response.data ?? [] : [];
        RefreshItems(loadFailed: !response.isValid);
    }

    public Orders? FindOrder(Guid id) => _orders.FirstOrDefault(o => o.Id == id);

    /// <summary>Avança o status e atualiza só o card afetado (sem recarregar a lista inteira).</summary>
    public async Task<ResponseData<Orders>> AdvanceStatusAsync(Guid orderId)
    {
        var response = await _ordersService.AdvanceStatus(orderId, _session.RestaurantId);
        if (response.isValid && response.data is not null)
        {
            var local = FindOrder(orderId);
            if (local is not null)
                local.Status = response.data.Status;
            RefreshItems();
        }
        return response;
    }

    public async Task<ResponseData<string>> DeleteClosedAsync()
    {
        var response = await _ordersService.DeleteClosedOrders(_session.RestaurantId);
        if (response.isValid)
            await LoadAsync();
        return response;
    }

    /// <summary>
    /// Aplica aba e busca (só dígitos procura a mesa; com letras, prefixo "PD" ou "#", procura o código)
    /// e ordena pelo fluxo da cozinha: novos primeiro, fechados por último e, dentro do status, pela mesa.
    /// </summary>
    private void RefreshItems(bool loadFailed = false)
    {
        IEnumerable<Orders> filtered = _orders;
        if (StatusFilter is { } status)
            filtered = filtered.Where(o => o.Status == status);

        var search = SearchText?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            filtered = search.All(char.IsDigit) && !DisplayCode.LooksLikeCode(DisplayCode.Order, search)
                ? filtered.Where(o => (o.TableNumber ?? string.Empty).Contains(search.TrimStart('0') is { Length: > 0 } t ? t : search))
                : filtered.Where(o => DisplayCode.Matches(DisplayCode.Order, o.Id, search));
        }

        Items.Clear();
        foreach (var order in filtered
                     .OrderBy(o => o.Status)
                     .ThenBy(o => int.TryParse(o.TableNumber, out var n) ? n : int.MaxValue))
            Items.Add(ToCardItem(order));

        IsEmpty = Items.Count == 0;
        (EmptyTitle, EmptyDescription) = loadFailed
            ? ("Nenhum pedido por aqui", "Não foi possível carregar os pedidos agora. Tente novamente em instantes.")
            : !string.IsNullOrEmpty(search)
                ? ("Nenhum pedido encontrado", "Nenhum pedido corresponde à busca. Tente outra mesa ou código.")
                : StatusFilter switch
                {
                    null => ("Nenhum pedido por aqui", "Clique em \"+\" para registrar o primeiro pedido."),
                    OrderStatusEnum.NEW => ("Nenhum pedido novo", "Os pedidos recém-registrados aparecem aqui."),
                    OrderStatusEnum.PREPARING => ("Nada sendo preparado", "Pedidos em preparo na cozinha aparecem aqui."),
                    OrderStatusEnum.IN_ATTENDEMENT => ("Nenhum pedido em atendimento", "Pedidos já servidos à mesa aparecem aqui."),
                    _ => ("Nenhum pedido fechado", "Pedidos concluídos aparecem aqui.")
                };
    }

    /// <summary>Código do pedido exibido na tela (ex.: PD-A1B2C3).</summary>
    public static string Code(Guid id) => DisplayCode.For(DisplayCode.Order, id);

    public static OrderCardItem ToCardItem(Orders order)
    {
        var names = (order.Dishes ?? []).Select(d => d.Name ?? string.Empty).ToList();
        var summary = names.Count switch
        {
            0 => "Sem pratos",
            <= 2 => string.Join(", ", names),
            _ => $"{string.Join(", ", names.Take(2))} +{names.Count - 2}"
        };

        return new OrderCardItem(
            order.Id,
            Code(order.Id),
            int.TryParse(order.TableNumber, out var table) ? $"Mesa {table:D2}" : $"Mesa {order.TableNumber}",
            order.Waiter?.FullName ?? "—",
            summary,
            MoneyText.Format(order.Total),
            order.Status);
    }
}

/// <summary>Dados prontos para exibir no card do pedido.</summary>
public record OrderCardItem(
    Guid Id,
    string Code,
    string TableLabel,
    string WaiterName,
    string DishesSummary,
    string TotalText,
    OrderStatusEnum Status);
