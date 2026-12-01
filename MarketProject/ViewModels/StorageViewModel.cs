using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Rango.App.Services;
using Rango.Business.DTOs;
using Rango.Business.Enums;
using Rango.Business.Helpers;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;

namespace Rango.App.ViewModels;

public partial class StorageViewModel : ViewModelBase
{
    private const string DefaultEmptyDescription =
        "Clique em \"Adicionar Novo Produto\" para cadastrar o primeiro item do estoque.";

    private readonly IProductsService _productsService;
    private readonly ISupplierServices _supplierServices;
    private readonly IUserSession _session;
    private List<Products> _products = [];

    /// <summary>Linhas exibidas no ProductsDataGrid (já filtradas pela busca).</summary>
    public ObservableCollection<ProductDataGrid> Items { get; } = [];

    /// <summary>Índice do SchedComboBox: 0 = dias úteis, 1 = finais de semana, 2 = eventos (mesma ordem de LimitsContext).</summary>
    [ObservableProperty]
    private int _selectedLimitIndex;

    /// <summary>Texto da busca: "PR-..." filtra pelo código, só dígitos pelo GTIN, senão pelo nome.</summary>
    [ObservableProperty]
    private string? _searchText;

    /// <summary>Verdadeiro depois do carregamento quando não há produtos: a tela mostra o estado vazio no lugar do grid.</summary>
    [ObservableProperty]
    private bool _isEmpty;

    /// <summary>A busca não encontrou nenhum produto (mas o estoque não está vazio).</summary>
    [ObservableProperty]
    private bool _hasNoSearchResults;

    [ObservableProperty]
    private string _emptyDescription = DefaultEmptyDescription;

    public StorageViewModel(IProductsService productsService, ISupplierServices supplierServices, IUserSession session)
    {
        _productsService = productsService;
        _supplierServices = supplierServices;
        _session = session;
    }

    partial void OnSelectedLimitIndexChanged(int value) => RefreshItems();

    partial void OnSearchTextChanged(string? value) => RefreshItems();

    /// <summary>Busca os produtos do restaurante do usuário logado e atualiza o grid (ou o estado vazio).</summary>
    public async Task LoadProductsAsync()
    {
        var response = await _productsService.GetProducts(_session.RestaurantId);

        _products = response.isValid ? response.data ?? [] : [];
        EmptyDescription = response.isValid
            ? DefaultEmptyDescription
            : "Não foi possível carregar o estoque agora. Tente novamente em instantes.";
        RefreshItems();
    }

    /// <summary>Um produto só pode ser cadastrado se o restaurante tiver ao menos um fornecedor.</summary>
    public async Task<bool> HasSuppliersAsync()
    {
        var response = await _supplierServices.GetSuppliersToSelect(_session.RestaurantId);
        return response.isValid && response.data is { Count: > 0 };
    }

    /// <summary>Produto completo (com limites e fornecedor) da linha selecionada no grid.</summary>
    public Products? FindProduct(ProductDataGrid row) => _products.FirstOrDefault(p => p.Id == row.Id);

    public async Task<ResponseData<string>> DeleteAsync(ProductDataGrid row)
    {
        var response = await _productsService.DeleteProduct(row.Id, _session.RestaurantId);
        if (response.isValid)
            await LoadProductsAsync();
        return response;
    }

    private void RefreshItems()
    {
        var context = Enum.IsDefined(typeof(LimitsContext), SelectedLimitIndex)
            ? (LimitsContext)SelectedLimitIndex
            : LimitsContext.WEEKEDAYS;

        IEnumerable<Products> filtered = _products;
        var search = SearchText?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            if (DisplayCode.LooksLikeCode(DisplayCode.Product, search))
                filtered = filtered.Where(p => DisplayCode.Matches(DisplayCode.Product, p.Id, search));
            else if (search.All(char.IsDigit))
                filtered = filtered.Where(p => (p.Gtin ?? string.Empty).Contains(search));
            else
                filtered = filtered.Where(p => (p.Name ?? string.Empty).Contains(search, StringComparison.CurrentCultureIgnoreCase));
        }

        Items.Clear();
        foreach (var product in filtered)
            Items.Add(ProductToDataGrid(product, context));

        IsEmpty = _products.Count == 0;
        HasNoSearchResults = !IsEmpty && Items.Count == 0;
    }

    public static ProductDataGrid ProductToDataGrid(Products prod, LimitsContext options)
    {
        var limit = prod.Limits?.FirstOrDefault(l => l.Context == options);
        var supplier = prod.Suppliers?.FirstOrDefault();

        return new ProductDataGrid(
            prod.Id,
            DisplayCode.For(DisplayCode.Product, prod.Id),
            prod.Gtin ?? string.Empty,
            prod.Name ?? string.Empty,
            prod.Total,
            supplier?.DisplayName ?? supplier?.LegalName ?? "—",
            limit?.MinLimit ?? 0,
            limit?.MaxLimit ?? 0);
    }
}

public record ProductDataGrid(Guid Id, string Code, string Gtin, string Name, decimal Total, string Supply, decimal Min, decimal Max);
