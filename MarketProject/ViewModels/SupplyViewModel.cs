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

public partial class SupplyViewModel : ViewModelBase
{
    private readonly ISupplierServices _supplierServices;
    private readonly IUserSession _session;
    private List<Suppliers> _suppliers = [];

    private const string DefaultEmptyDescription =
        "Clique em \"Cadastrar Fornecedor\" para adicionar o primeiro fornecedor do restaurante.";

    /// <summary>Verdadeiro depois do carregamento quando não há fornecedores: a tela mostra o estado vazio no lugar do grid.</summary>
    [ObservableProperty]
    private bool _isEmpty;

    [ObservableProperty]
    private string _emptyDescription = DefaultEmptyDescription;

    /// <summary>Linhas exibidas no SupplyDataGrid.</summary>
    public ObservableCollection<SupplyDataGrid> Items { get; } = [];

    /// <summary>Texto da busca: "SP-..." filtra pelo código, com dígitos pelo CNPJ, senão pelo nome.</summary>
    [ObservableProperty]
    private string? _searchText;

    public SupplyViewModel(ISupplierServices supplierServices, IUserSession session)
    {
        _supplierServices = supplierServices;
        _session = session;
    }

    partial void OnSearchTextChanged(string? value) => RefreshItems();

    /// <summary>Busca os fornecedores do restaurante do usuário logado e atualiza o grid.</summary>
    public async Task LoadSuppliersAsync()
    {
        var response = await _supplierServices.FindAll(_session.RestaurantId);

        _suppliers = response.isValid ? response.data ?? [] : [];
        EmptyDescription = response.isValid
            ? DefaultEmptyDescription
            : "Não foi possível carregar os fornecedores agora. Tente novamente em instantes.";
        IsEmpty = _suppliers.Count == 0;
        SupplierInDelivery = _suppliers.FirstOrDefault(s => s.Status == SupplierStatus.IN_TRANSIT);
        RefreshItems();
    }

    /// <summary>Fornecedor com entrega em andamento (só existe uma por restaurante).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDeliveryInProgress))]
    private Suppliers? _supplierInDelivery;

    public bool IsDeliveryInProgress => SupplierInDelivery is not null;

    public async Task<ResponseData<string>> FinishDeliveryAsync()
    {
        var response = await _supplierServices.FinishDelivery(_session.RestaurantId);
        if (response.isValid)
            await LoadSuppliersAsync();
        return response;
    }

    /// <summary>Fornecedor completo (com endereço e produtos) da linha selecionada.</summary>
    public Suppliers? FindSupplier(SupplyDataGrid row) => _suppliers.FirstOrDefault(s => s.Id == row.Id);

    public async Task<ResponseData<string>> DeleteAsync(SupplyDataGrid row)
    {
        var response = await _supplierServices.Delete(row.Id);
        if (response.isValid)
            await LoadSuppliersAsync();
        return response;
    }

    private void RefreshItems()
    {
        IEnumerable<Suppliers> filtered = _suppliers;

        var search = SearchText?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            var digits = TextFormat.OnlyDigits(search);
            if (DisplayCode.LooksLikeCode(DisplayCode.Supplier, search))
                filtered = filtered.Where(s => DisplayCode.Matches(DisplayCode.Supplier, s.Id, search));
            else if (search.Any(char.IsDigit))
                filtered = filtered.Where(s => (s.Cnpj ?? string.Empty).Contains(digits));
            else
                filtered = filtered.Where(s => (s.DisplayName ?? string.Empty).Contains(search, StringComparison.CurrentCultureIgnoreCase));
        }

        Items.Clear();
        foreach (var supplier in filtered)
            Items.Add(SuppliesToDataGrid(supplier));
    }

    public static SupplyDataGrid SuppliesToDataGrid(Suppliers supply)
    {
        var products = supply.Products ?? [];
        var productsText = string.Join(", ", products.Take(2).Select(p => p.Name));
        if (products.Count > 2)
            productsText += $" +{products.Count - 2}";

        return new SupplyDataGrid(
            supply.Id,
            DisplayCode.For(DisplayCode.Supplier, supply.Id),
            TextFormat.Cnpj(supply.Cnpj),
            supply.DisplayName ?? supply.LegalName ?? string.Empty,
            TextFormat.Phone(supply.PhoneNumber),
            TextFormat.Cep(supply.Addresses?.FirstOrDefault()?.Cep),
            productsText,
            supply.Status == SupplierStatus.IN_TRANSIT ? $"{supply.Deadline} dias (em entrega)" : $"{supply.Deadline} dias");
    }
}

public record SupplyDataGrid(Guid Id, string Code, string Cnpj, string Name, string Phone, string Cep, string Products, string Date);
