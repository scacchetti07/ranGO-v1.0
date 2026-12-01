using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Rango.App.Services;
using Rango.Business.Enums;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;

namespace Rango.App.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly ISupplierServices _supplierServices;
    private readonly IProductsService _productsService;
    private readonly IUserSession _session;

    /// <summary>Fornecedor com entrega em andamento (exibido no SupplyDashboardCard).</summary>
    [ObservableProperty]
    private Suppliers? _currentSupply;

    /// <summary>Quantidade de produtos ativos no estoque (StorageDashboardCard).</summary>
    [ObservableProperty]
    private int _productCount;

    /// <summary>Ocupação do estoque em % da soma dos limites máximos do dia (StorageDashboardCard).</summary>
    [ObservableProperty]
    private double _stockPercentage;

    /// <summary>Pedidos não fechados (OrderDashboardCard).</summary>
    [ObservableProperty]
    private int _openOrders;

    /// <summary>% dos pedidos em andamento sobre o total de pedidos (OrderDashboardCard).</summary>
    [ObservableProperty]
    private double _openOrdersPercentage;

    /// <summary>Os 3 pratos adicionados mais recentemente ao cardápio.</summary>
    public ObservableCollection<Dishes> MostRecentlyFood { get; } = [];

    [ObservableProperty]
    private bool _hasNoRecentFood;

    private readonly IOrdersService _ordersService;
    private readonly IDishesService _dishesService;
    private readonly DispatcherTimer _refreshDebounce;
    private bool _isLoading;
    private bool _reloadPending;

    /// <summary>
    /// Escuta as alterações feitas em qualquer tela e recarrega o resumo. Vários avisos seguidos
    /// (ex.: salvar um prato que também muda pedidos) são agrupados em uma única recarga.
    /// </summary>
    public DashboardViewModel(
        ISupplierServices supplierServices,
        IProductsService productsService,
        IOrdersService ordersService,
        IDishesService dishesService,
        IUserSession session,
        IDataChangeNotifier notifier)
    {
        _supplierServices = supplierServices;
        _productsService = productsService;
        _ordersService = ordersService;
        _dishesService = dishesService;
        _session = session;

        _refreshDebounce = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
        _refreshDebounce.Tick += async (_, _) =>
        {
            _refreshDebounce.Stop();
            await LoadAsync();
        };
        notifier.Changed += (_, _) => Dispatcher.UIThread.Post(() =>
        {
            _refreshDebounce.Stop();
            _refreshDebounce.Start();
        });
    }

    /// <summary>
    /// Carrega os indicadores. Se uma recarga for pedida enquanto outra está em andamento,
    /// ela é executada logo em seguida, para nunca exibir dados desatualizados.
    /// </summary>
    public async Task LoadAsync()
    {
        if (_isLoading)
        {
            _reloadPending = true;
            return;
        }

        _isLoading = true;
        try
        {
            do
            {
                _reloadPending = false;
                await LoadIndicatorsAsync();
            } while (_reloadPending);
        }
        finally
        {
            _isLoading = false;
        }
    }

    private async Task LoadIndicatorsAsync()
    {
        var delivery = await _supplierServices.GetSupplierInDelivery(_session.RestaurantId);
        CurrentSupply = delivery.isValid ? delivery.data : null;

        var products = await _productsService.GetProducts(_session.RestaurantId);
        var list = products.isValid ? products.data ?? [] : [];
        ProductCount = list.Count;
        StockPercentage = CalculateStockPercentage(list, DateTime.Today);

        var orders = await _ordersService.GetOrders(_session.RestaurantId);
        var orderList = orders.isValid ? orders.data ?? [] : [];
        OpenOrders = orderList.Count(o => o.Status != OrderStatusEnum.CLOSED);
        OpenOrdersPercentage = orderList.Count == 0 ? 0 : OpenOrders * 100.0 / orderList.Count;

        var dishes = await _dishesService.GetDishes(_session.RestaurantId);
        if (dishes.isValid)
        {
            var recent = (dishes.data ?? []).OrderByDescending(d => d.CreatedAt).Take(3).ToList();
            if (!SameDishes(MostRecentlyFood, recent))
            {
                MostRecentlyFood.Clear();
                foreach (var dish in recent)
                    MostRecentlyFood.Add(dish);
            }
        }
        HasNoRecentFood = MostRecentlyFood.Count == 0;
    }

    /// <summary>Evita recriar os cards (e recarregar as fotos) quando os pratos recentes não mudaram.</summary>
    private static bool SameDishes(IList<Dishes> current, IList<Dishes> next)
        => current.Count == next.Count && current.Zip(next).All(pair =>
            pair.First.Id == pair.Second.Id &&
            pair.First.UpdatedAt == pair.Second.UpdatedAt &&
            pair.First.Name == pair.Second.Name &&
            pair.First.Price == pair.Second.Price &&
            pair.First.PhotoUrl == pair.Second.PhotoUrl &&
            pair.First.IsAvailable == pair.Second.IsAvailable);

    /// <summary>
    /// Soma do total em estoque dividida pela soma dos limites máximos do contexto do dia
    /// (fins de semana no sábado/domingo, dias úteis nos demais). Produtos sem máximo definido não entram.
    /// </summary>
    public static double CalculateStockPercentage(IEnumerable<Products> products, DateTime today)
    {
        var context = today.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday
            ? LimitsContext.WEEKENDS
            : LimitsContext.WEEKEDAYS;

        decimal total = 0, max = 0;
        foreach (var product in products)
        {
            var limit = product.Limits?.FirstOrDefault(l => l.Context == context);
            if (limit is null || limit.MaxLimit <= 0) continue;

            total += Math.Min(product.Total, limit.MaxLimit);
            max += limit.MaxLimit;
        }

        return max == 0 ? 0 : (double)(total / max * 100);
    }
}
