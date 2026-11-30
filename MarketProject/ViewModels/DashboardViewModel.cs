using System;
using System.Collections.Generic;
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

    // TODO: Carregar os 3 últimos pratos do cardápio quando o mapeamento de dishes/menu estiver pronto.
    public List<Dishes> MostRecentlyFood { get; set; } = new();

    public DashboardViewModel(ISupplierServices supplierServices, IProductsService productsService, IUserSession session)
    {
        _supplierServices = supplierServices;
        _productsService = productsService;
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

            // Um produto acima do máximo conta como 100% dele, para não mascarar os que estão em falta
            total += Math.Min(product.Total, limit.MaxLimit);
            max += limit.MaxLimit;
        }

        return max == 0 ? 0 : (double)(total / max * 100);
    }
}
