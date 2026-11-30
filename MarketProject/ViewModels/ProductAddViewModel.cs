using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Rango.App.Services;
using Rango.Business.DTOs.Products;
using Rango.Business.DTOs.Suppliers;
using Rango.Business.Enums;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Rango.App.ViewModels;

public partial class ProductAddViewModel : ViewModelBase
{
    private readonly IProductsService _productsService;
    private readonly ISupplierServices _supplierServices;
    private readonly IUserSession _session;

    /// <summary>Disparado quando o produto foi salvo com sucesso.</summary>
    public event Action<ProductDto>? ProductSaved;

    /// <summary>Disparado quando o salvamento falha (validação ou serviço), com a mensagem para o usuário.</summary>
    public event Action<string>? SaveFailed;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Informe o nome do produto")]
    [MaxLength(255)]
    private string _productName = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Informe o GTIN")]
    [RegularExpression(@"^(\d{8}|\d{12,14})$", ErrorMessage = "GTIN deve ter 8, 12, 13 ou 14 dígitos")]
    private string _gtin = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    // Preço digitado no formato brasileiro ("12,50" ou "1.234,50")
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(ProductAddViewModel), nameof(ValidatePrice))]
    private string? _priceText;

    public decimal? Price => TryParsePrice(PriceText);

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Escolha a unidade")]
    private MeasureUnity? _measure;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Informe a validade")]
    [CustomValidation(typeof(ProductAddViewModel), nameof(ValidateValidity))]
    private DateTimeOffset? _validity;

    [ObservableProperty]
    private SupplierListDto? _selectedSupplier;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(ProductAddViewModel), nameof(ValidateQuantity))]
    private decimal _quantity;

    // Limite de numeric(10,2) no banco. Não usar [Range(typeof(decimal), "...")]: ele converte os
    // limites com a cultura atual e, em pt-BR, "99999999.99" é inválido (lança ArgumentException).
    private const decimal MaxStockValue = 99_999_999.99m;

    public static ValidationResult? ValidateQuantity(decimal quantity, ValidationContext context)
        => quantity is >= 0 and <= MaxStockValue
            ? ValidationResult.Success
            : new ValidationResult("Quantidade inválida");

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SubmitButtonText), nameof(FormTitle))]
    private bool _isEditMode;

    public string SubmitButtonText => IsEditMode ? "Editar" : "Adicionar";

    public string FormTitle => IsEditMode ? "Editar produto do estoque" : "Adicionar novo produto";

    /// <summary>Limites mín./máx. do estoque (dias úteis, fins de semana e eventos).</summary>
    public RegisterMinMaxViewModel Limits { get; } = new();

    public ObservableCollection<SupplierListDto> Suppliers { get; } = [];

    // TODO: Adicionar "Unidade (un)" quando existir um valor equivalente em MeasureUnity.
    public IReadOnlyList<MeasureOptions> Measures { get; } =
    [
        new MeasureOptions(MeasureUnity.KG, "Quilo (kg)"),
        new MeasureOptions(MeasureUnity.G,  "Grama (g)"),
        new MeasureOptions(MeasureUnity.L,  "Litro (L)"),
        new MeasureOptions(MeasureUnity.ML, "Mililitro (ml)"),
    ];

    /// <summary>Indica se o usuário já digitou algo (usado para confirmar antes de sair da tela).</summary>
    public bool HasUnsavedData =>
        !string.IsNullOrWhiteSpace(ProductName) ||
        !string.IsNullOrWhiteSpace(Description) ||
        !string.IsNullOrWhiteSpace(Gtin) ||
        !string.IsNullOrWhiteSpace(PriceText) ||
        SelectedSupplier is not null ||
        Quantity != 0;

    public ProductAddViewModel(IProductsService productsService, ISupplierServices supplierServices, IUserSession session)
    {
        _productsService = productsService;
        _supplierServices = supplierServices;
        _session = session;
    }

    /// <summary>Carrega os fornecedores do restaurante do usuário logado para o AutoComplete.</summary>
    public async Task LoadSuppliersAsync()
    {
        var response = await _supplierServices.GetSuppliersToSelect(_session.RestaurantId);
        if (!response.isValid)
        {
            SaveFailed?.Invoke(response.message);
            return;
        }

        Suppliers.Clear();
        foreach (var supplier in response.data ?? [])
            Suppliers.Add(supplier);
    }

    /// <summary>Coloca a tela em modo de edição preenchendo os campos com o produto informado.</summary>
    public void LoadForEdit(Products product)
    {
        IsEditMode = true;

        Gtin = product.Gtin ?? string.Empty;
        ProductName = product.Name ?? string.Empty;
        Description = product.Description ?? string.Empty;
        PriceText = product.Price.ToString("N2", PtBr);
        Measure = product.Measure;
        Validity = new DateTimeOffset(product.Validity.ToDateTime(TimeOnly.MinValue));
        Quantity = product.Total;

        foreach (var limit in product.Limits ?? [])
        {
            int min = (int)limit.MinLimit, max = (int)limit.MaxLimit;
            switch (limit.Context)
            {
                case LimitsContext.WEEKEDAYS: Limits.WeekdaysMin = min; Limits.WeekdaysMax = max; break;
                case LimitsContext.WEEKENDS:  Limits.WeekendsMin = min; Limits.WeekendsMax = max; break;
                case LimitsContext.EVENTS:    Limits.EventsMin = min;   Limits.EventsMax = max;   break;
            }
        }

        var supplier = product.Suppliers?.FirstOrDefault();
        SelectedSupplier = supplier is null
            ? null
            : new SupplierListDto(supplier.Id, supplier.DisplayName ?? supplier.LegalName ?? string.Empty);
    }

    [RelayCommand]
    internal async Task HandleNewProductAsync()
    {
        ValidateAllAndShowErrors();
        if (HasErrors)
        {
            SaveFailed?.Invoke("Existem campos inválidos ou não preenchidos. Verifique os campos destacados.");
            return;
        }

        if (Limits.WeekdaysMax <= Limits.WeekdaysMin ||
            Limits.WeekendsMax <= Limits.WeekendsMin ||
            Limits.EventsMax <= Limits.EventsMin)
        {
            SaveFailed?.Invoke("Estoque máximo não pode ser inferior ou igual ao mínimo.");
            return;
        }

        // Em modo edição o fornecedor não é exibido/alterado
        if (!IsEditMode && SelectedSupplier is null)
        {
            SaveFailed?.Invoke("Selecione um fornecedor existente no sistema!");
            return;
        }

        try
        {
            var product = BuildProductDto();
            var response = IsEditMode
                ? await _productsService.UpdateProduct(product)
                : await _productsService.AddProduct(product);

            if (!response.isValid)
            {
                SaveFailed?.Invoke(response.message);
                return;
            }

            ProductSaved?.Invoke(product);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            SaveFailed?.Invoke("Ocorreu um erro inesperado ao salvar o produto no estoque.");
        }
    }

    /// <summary>Limpa todos os campos, inclusive os limites do estoque.</summary>
    public void Clear()
    {
        Gtin = string.Empty;
        ProductName = string.Empty;
        Description = string.Empty;
        PriceText = null;
        Measure = null;
        Validity = null;
        SelectedSupplier = null;
        Quantity = 0;

        Limits.WeekdaysMin = Limits.WeekdaysMax = 0;
        Limits.WeekendsMin = Limits.WeekendsMax = 0;
        Limits.EventsMin = Limits.EventsMax = 0;

        ResetErrorDisplay();
    }

    private ProductDto BuildProductDto() => new(
        Gtin: Gtin,
        Name: ProductName.Trim(),
        SupplierId: SelectedSupplier?.Id,
        Price: Price!.Value,
        Measure: Measure!.Value,
        Validity: DateOnly.FromDateTime(Validity!.Value.Date),
        RestaurantId: _session.RestaurantId,
        Limits:
        [
            new LimitsDto(Limits.WeekdaysMin, Limits.WeekdaysMax, LimitsContext.WEEKEDAYS),
            new LimitsDto(Limits.WeekendsMin, Limits.WeekendsMax, LimitsContext.WEEKENDS),
            new LimitsDto(Limits.EventsMin, Limits.EventsMax, LimitsContext.EVENTS),
        ],
        Quantity: Quantity,
        Description: string.IsNullOrWhiteSpace(Description) ? null : Description.Trim());

    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    private static decimal? TryParsePrice(string? text)
        => decimal.TryParse(text, NumberStyles.Number, PtBr, out var value) ? value : null;

    public static ValidationResult? ValidatePrice(string? priceText, ValidationContext context)
    {
        if (string.IsNullOrWhiteSpace(priceText))
            return new ValidationResult("Informe o preço");

        var price = TryParsePrice(priceText);
        return price is > 0 and <= MaxStockValue
            ? ValidationResult.Success
            : new ValidationResult("Preço inválido");
    }

    public static ValidationResult? ValidateValidity(DateTimeOffset? validity, ValidationContext context)
        => validity is not null && validity.Value.Date < DateTime.Today
            ? new ValidationResult($"A validade não pode ser anterior a hoje ({DateTime.Today:dd/MM/yyyy}).")
            : ValidationResult.Success;
}

public record MeasureOptions(MeasureUnity Value, string Label);
