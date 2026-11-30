using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Rango.App.Services;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;

namespace Rango.App.ViewModels;

/// <summary>Quitar produto: dá baixa de uma quantidade no total em estoque.</summary>
public partial class RemoveProductViewModel : ViewModelBase
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    private readonly IProductsService _productsService;
    private readonly IUserSession _session;
    private List<Products> _products = [];

    // Evita que preencher o GTIN a partir do nome (e vice-versa) dispare a busca de novo
    private bool _isFilling;

    /// <summary>Disparado após a baixa, com o produto já atualizado.</summary>
    public event Action<Products>? ProductWrittenOff;

    /// <summary>Disparado quando a baixa falha (validação ou serviço), com a mensagem para o usuário.</summary>
    public event Action<string>? WriteOffFailed;

    public ObservableCollection<string> ProductNames { get; } = [];

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(RemoveProductViewModel), nameof(ValidateProductName))]
    private string? _productName;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(RemoveProductViewModel), nameof(ValidateGtin))]
    private string? _gtin;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(RemoveProductViewModel), nameof(ValidateAmount))]
    private string? _amount;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentStockText))]
    private Products? _selectedProduct;

    public string CurrentStockText => SelectedProduct is null
        ? string.Empty
        : $"Estoque atual: {SelectedProduct.Total.ToString("N2", PtBr)} {SelectedProduct.Measure}";

    public bool HasUnsavedData =>
        !string.IsNullOrWhiteSpace(ProductName) ||
        !string.IsNullOrWhiteSpace(Gtin) ||
        !string.IsNullOrWhiteSpace(Amount);

    public RemoveProductViewModel(IProductsService productsService, IUserSession session)
    {
        _productsService = productsService;
        _session = session;
    }

    public async Task LoadProductsAsync()
    {
        var response = await _productsService.GetProducts(_session.RestaurantId);
        if (!response.isValid)
        {
            WriteOffFailed?.Invoke(response.message);
            return;
        }

        _products = response.data ?? [];
        ProductNames.Clear();
        foreach (var name in _products.Select(p => p.Name ?? string.Empty).Distinct())
            ProductNames.Add(name);
    }

    partial void OnProductNameChanged(string? value)
    {
        if (_isFilling) return;
        Select(_products.FirstOrDefault(p =>
            string.Equals(p.Name, value?.Trim(), StringComparison.CurrentCultureIgnoreCase)), fillName: false);
    }

    partial void OnGtinChanged(string? value)
    {
        if (_isFilling) return;
        Select(_products.FirstOrDefault(p => !string.IsNullOrEmpty(value) && p.Gtin == value.Trim()), fillName: true);
    }

    private void Select(Products? product, bool fillName)
    {
        SelectedProduct = product;

        if (product is not null)
        {
            _isFilling = true;
            try
            {
                if (fillName) ProductName = product.Name;
                else Gtin = product.Gtin;
            }
            finally
            {
                _isFilling = false;
            }
        }

        // O setter valida antes do OnXChanged: revalida com o produto já selecionado
        ValidateProperty(ProductName, nameof(ProductName));
        ValidateProperty(Gtin, nameof(Gtin));
        if (!string.IsNullOrWhiteSpace(Amount))
            ValidateProperty(Amount, nameof(Amount));
    }

    public static ValidationResult? ValidateProductName(string? name, ValidationContext context)
        => !string.IsNullOrWhiteSpace(name) && ((RemoveProductViewModel)context.ObjectInstance).SelectedProduct is null
            ? new ValidationResult("Produto não encontrado no estoque!")
            : ValidationResult.Success;

    public static ValidationResult? ValidateGtin(string? gtin, ValidationContext context)
        => !string.IsNullOrWhiteSpace(gtin) && ((RemoveProductViewModel)context.ObjectInstance).SelectedProduct is null
            ? new ValidationResult("GTIN não encontrado no estoque!")
            : ValidationResult.Success;

    public static ValidationResult? ValidateAmount(string? amount, ValidationContext context)
    {
        if (!decimal.TryParse(amount, NumberStyles.Number, PtBr, out var value) || value <= 0)
            return new ValidationResult("Informe uma quantidade maior que zero.");

        var product = ((RemoveProductViewModel)context.ObjectInstance).SelectedProduct;
        return product is not null && value > product.Total
            ? new ValidationResult("Quantidade maior que o estoque atual.")
            : ValidationResult.Success;
    }

    [RelayCommand]
    private async Task WriteOffAsync()
    {
        ValidateAllAndShowErrors();
        if (SelectedProduct is null)
        {
            WriteOffFailed?.Invoke("Selecione um produto do estoque pelo nome ou pelo GTIN.");
            return;
        }
        if (HasErrors)
        {
            WriteOffFailed?.Invoke("Existem campos inválidos ou não preenchidos. Verifique os campos destacados.");
            return;
        }

        var amount = decimal.Parse(Amount!, NumberStyles.Number, PtBr);
        var response = await _productsService.WriteOffProduct(SelectedProduct.Id, amount, _session.RestaurantId);
        if (!response.isValid || response.data is null)
        {
            WriteOffFailed?.Invoke(response.message);
            return;
        }

        ProductWrittenOff?.Invoke(response.data);
    }
}
