using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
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

    public DashboardViewModel(
        ISupplierServices supplierServices,
        IProductsService productsService,
        IOrdersService ordersService,
        IDishesService dishesService,
        IUserSession session)
    {
        _supplierServices = supplierServices;
        _productsService = productsService;
        _ordersService = ordersService;
        _dishesService = dishesService;
        _session = session;
    }

    public async Task LoadAsync()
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
        MostRecentlyFood.Clear();
        foreach (var dish in (dishes.isValid ? dishes.data ?? [] : []).OrderByDescending(d => d.CreatedAt).Take(3))
            MostRecentlyFood.Add(dish);
        HasNoRecentFood = MostRecentlyFood.Count == 0;
    }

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
