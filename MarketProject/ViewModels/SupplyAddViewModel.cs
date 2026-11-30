using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Rango.App.Helpers;
using Rango.App.Services;
using Rango.Business.DTOs.Adresses;
using Rango.Business.DTOs.Products;
using Rango.Business.DTOs.Suppliers;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;

namespace Rango.App.ViewModels;

public partial class SupplyAddViewModel : ViewModelBase
{
    private readonly ISupplierServices _supplierServices;
    private readonly IAddressesServices _addressesServices;
    private readonly IProductsService _productsService;
    private readonly IUserSession _session;

    private Guid? _editingSupplierId;
    private List<ProductToSupplierDto> _stockProducts = [];

    // Evita disparar as consultas de CNPJ/CEP enquanto os campos são preenchidos por código
    private bool _isFilling;

    /// <summary>Disparado quando o fornecedor foi salvo com sucesso, com o nome do fornecedor.</summary>
    public event Action<string>? SupplierSaved;

    /// <summary>Disparado quando o salvamento falha (validação ou serviço), com a mensagem para o usuário.</summary>
    public event Action<string>? SaveFailed;

    // CNPJ
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(SupplyAddViewModel), nameof(ValidateCnpj))]
    private string? _cnpj;

    public static ValidationResult? ValidateCnpj(string? cnpj, ValidationContext context)
        => CheckDigits(cnpj, [14], "CNPJ está incompleto e é obrigatório!");

    // Nome fantasia (exibido) e razão social (vem da consulta do CNPJ)
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Nome do fornecedor é obrigatório!")]
    [MaxLength(255)]
    private string? _name;

    private string? _legalName;

    // CEP
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(SupplyAddViewModel), nameof(ValidateCep))]
    private string? _cep;

    public static ValidationResult? ValidateCep(string? cep, ValidationContext context)
        => CheckDigits(cep, [8], "CEP está incompleto e é obrigatório!");

    // Endereço
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Endereço é obrigatório!")]
    [MaxLength(255)]
    private string? _street;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Nº é obrigatório!")]
    [MaxLength(5)]
    private string? _number;

    private string? _neighborhood;
    private string? _city;
    private string? _complement;

    // Prazo de entrega (dias)
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(SupplyAddViewModel), nameof(ValidateDeadline))]
    private string? _deadline;

    public static ValidationResult? ValidateDeadline(string? deadline, ValidationContext context)
        => int.TryParse(deadline, out var days) && days > 0
            ? ValidationResult.Success
            : new ValidationResult("Prazo deve ser maior que zero!");

    // Telefone: 0 = fixo (10 dígitos), 1 = WhatsApp/celular (11 dígitos)
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(SupplyAddViewModel), nameof(ValidatePhone))]
    private string? _phone;

    [ObservableProperty]
    private int _phoneTypeIndex;

    public static ValidationResult? ValidatePhone(string? phone, ValidationContext context)
    {
        var expected = ((SupplyAddViewModel)context.ObjectInstance).PhoneTypeIndex == 0 ? 10 : 11;
        return CheckDigits(phone, [expected], "Telefone está incompleto!");
    }

    // Email
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(SupplyAddViewModel), nameof(ValidateEmail))]
    private string? _email;

    public static ValidationResult? ValidateEmail(string? email, ValidationContext context)
        => email is null || !email.Contains('@') || !email.Contains('.')
            ? new ValidationResult("Email deve conter '@' e '.'")
            : ValidationResult.Success;

    // Produto digitado no AutoComplete (ainda não confirmado com 'Enter')
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(SupplyAddViewModel), nameof(ValidateProductName))]
    private string? _productName;

    public static ValidationResult? ValidateProductName(string? productName, ValidationContext context)
    {
        if (string.IsNullOrEmpty(productName))
            return ValidationResult.Success;

        var vm = (SupplyAddViewModel)context.ObjectInstance;
        return vm._stockProducts.Any(p => p.Name.Contains(productName, StringComparison.CurrentCultureIgnoreCase))
            ? new ValidationResult("Produto não foi adicionado. Clique 'Enter'")
            : new ValidationResult("Produto digitado não existe no estoque!");
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SubmitButtonText))]
    private bool _isEditMode;

    public string SubmitButtonText => IsEditMode ? "Editar" : "Adicionar";

    /// <summary>Produtos do estoque que ainda não foram vinculados (itens do AutoComplete).</summary>
    public ObservableCollection<string> AvailableProductNames { get; } = [];

    /// <summary>Produtos vinculados ao fornecedor (exibidos como tags).</summary>
    public ObservableCollection<ProductToSupplierDto> SelectedProducts { get; } = [];

    public bool HasUnsavedData =>
        !string.IsNullOrWhiteSpace(TextFormat.OnlyDigits(Cnpj)) ||
        !string.IsNullOrWhiteSpace(Name) ||
        !string.IsNullOrWhiteSpace(Street) ||
        !string.IsNullOrWhiteSpace(Deadline) ||
        !string.IsNullOrWhiteSpace(Email) ||
        SelectedProducts.Count > 0;

    public SupplyAddViewModel(
        ISupplierServices supplierServices,
        IAddressesServices addressesServices,
        IProductsService productsService,
        IUserSession session)
    {
        _supplierServices = supplierServices;
        _addressesServices = addressesServices;
        _productsService = productsService;
        _session = session;
    }

    /// <summary>Carrega os produtos do estoque do restaurante para o AutoComplete.</summary>
    public async Task LoadProductsAsync()
    {
        var response = await _productsService.GetProducts(_session.RestaurantId);
        if (!response.isValid)
        {
            SaveFailed?.Invoke(response.message);
            return;
        }

        _stockProducts = (response.data ?? [])
            .Select(p => new ProductToSupplierDto(p.Id, p.Name ?? string.Empty))
            .ToList();
        RefreshAvailableProducts();
    }

    /// <summary>Coloca a tela em modo de edição preenchendo os campos com o fornecedor informado.</summary>
    public void LoadForEdit(Suppliers supplier)
    {
        _isFilling = true;
        try
        {
            IsEditMode = true;
            _editingSupplierId = supplier.Id;

            Cnpj = supplier.Cnpj;
            Name = supplier.DisplayName;
            _legalName = supplier.LegalName;
            Deadline = supplier.Deadline.ToString();
            Email = supplier.Email;
            PhoneTypeIndex = TextFormat.OnlyDigits(supplier.PhoneNumber).Length == 11 ? 1 : 0;
            Phone = supplier.PhoneNumber;

            var address = supplier.Addresses?.FirstOrDefault();
            Cep = address?.Cep;
            Street = address?.Name;
            Number = address?.Number;
            _neighborhood = address?.Neighboorhood;
            _city = address?.City;
            _complement = address?.Complement;

            SelectedProducts.Clear();
            foreach (var product in supplier.Products ?? [])
                SelectedProducts.Add(new ProductToSupplierDto(product.Id, product.Name ?? string.Empty));
            RefreshAvailableProducts();
        }
        finally
        {
            _isFilling = false;
        }
    }

    /// <summary>Vincula o produto do estoque com o nome informado. Retorna false se não existir ou já estiver vinculado.</summary>
    public bool TryAddProduct(string? productName)
    {
        if (string.IsNullOrWhiteSpace(productName))
            return false;

        var product = _stockProducts.FirstOrDefault(p =>
            string.Equals(p.Name, productName.Trim(), StringComparison.CurrentCultureIgnoreCase));
        if (product is null || SelectedProducts.Any(p => p.Id == product.Id))
            return false;

        SelectedProducts.Add(product);
        ProductName = string.Empty;
        RefreshAvailableProducts();
        return true;
    }

    public void RemoveProduct(ProductToSupplierDto product)
    {
        SelectedProducts.Remove(product);
        RefreshAvailableProducts();
    }

    private void RefreshAvailableProducts()
    {
        AvailableProductNames.Clear();
        foreach (var product in _stockProducts.Where(p => SelectedProducts.All(s => s.Id != p.Id)))
            AvailableProductNames.Add(product.Name);
    }

    partial void OnPhoneTypeIndexChanged(int value) => ValidateProperty(Phone, nameof(Phone));

    partial void OnCnpjChanged(string? value)
    {
        var digits = TextFormat.OnlyDigits(value);
        if (_isFilling || IsEditMode || digits.Length != 14) return;
        _ = FillFromCnpjAsync(digits);
    }

    partial void OnCepChanged(string? value)
    {
        var digits = TextFormat.OnlyDigits(value);
        if (_isFilling || digits.Length != 8) return;
        _ = FillFromCepAsync(digits);
    }

    /// <summary>Preenche nome, contato e endereço a partir da consulta do CNPJ (ReceitaWS).</summary>
    private async Task FillFromCnpjAsync(string cnpj)
    {
        var response = await _supplierServices.ConsultaCNPJ(cnpj);
        if (!response.isValid || response.data is null)
        {
            Console.WriteLine(response.message);
            return;
        }

        var info = response.data;
        _legalName = info.LegalName;
        Name = info.FantasyName;
        if (!string.IsNullOrWhiteSpace(info.Email)) Email = info.Email.ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(info.Phone))
        {
            PhoneTypeIndex = info.Phone.Length == 11 ? 1 : 0;
            Phone = info.Phone;
        }
        if (!string.IsNullOrWhiteSpace(info.Number)) Number = info.Number;

        // O CEP dispara a busca no ViaCEP, que completa bairro e cidade
        Cep = info.Cep;
        if (!string.IsNullOrWhiteSpace(info.Street)) Street = info.Street;
    }

    /// <summary>Completa logradouro, bairro e cidade pelo ViaCEP. Retorna false se o CEP não existir.</summary>
    private async Task<bool> FillFromCepAsync(string cep)
    {
        var response = await _addressesServices.GetByViaCepAsync(cep);
        if (!response.isValid || response.data is null)
        {
            _neighborhood = _city = null;
            return false;
        }

        var address = response.data;
        Street = address.Street;
        _neighborhood = address.Neighborhood;
        _city = address.City;
        if (string.IsNullOrWhiteSpace(_complement)) _complement = address.Complement;
        return true;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        ValidateAllAndShowErrors();
        if (HasErrors)
        {
            SaveFailed?.Invoke("Existem campos inválidos ou não preenchidos. Verifique os campos destacados.");
            return;
        }

        try
        {
            // Bairro e cidade só vêm do ViaCEP: garante que o CEP digitado existe
            if (string.IsNullOrWhiteSpace(_city) && !await FillFromCepAsync(TextFormat.OnlyDigits(Cep)))
            {
                SaveFailed?.Invoke("CEP informado é inválido e não existe.");
                return;
            }

            var dto = BuildSupplierDto();
            var response = IsEditMode
                ? await _supplierServices.Update(_editingSupplierId!.Value, dto)
                : await _supplierServices.Add(dto);

            if (!response.isValid)
            {
                SaveFailed?.Invoke(response.message);
                return;
            }

            SupplierSaved?.Invoke(dto.FantasyName);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            SaveFailed?.Invoke("Ocorreu um erro inesperado ao salvar o fornecedor.");
        }
    }

    /// <summary>Limpa todos os campos e os produtos vinculados.</summary>
    public void Clear()
    {
        _isFilling = true;
        try
        {
            if (!IsEditMode) Cnpj = null;
            Name = null;
            _legalName = null;
            Cep = null;
            Street = null;
            Number = null;
            _neighborhood = _city = _complement = null;
            Deadline = null;
            Phone = null;
            Email = null;
            ProductName = null;
            SelectedProducts.Clear();
            RefreshAvailableProducts();
        }
        finally
        {
            _isFilling = false;
        }

        ResetErrorDisplay();
    }

    private SuppliersDto BuildSupplierDto() => new(
        LegalName: string.IsNullOrWhiteSpace(_legalName) ? Name! : _legalName,
        FantasyName: Name!,
        Cnpj: TextFormat.OnlyDigits(Cnpj),
        Products: SelectedProducts.ToList(),
        deadline: int.Parse(Deadline!),
        Address: new AddressDto(
            Cep: TextFormat.OnlyDigits(Cep),
            Name: Street!,
            Number: Number!,
            Neighborhood: _neighborhood ?? string.Empty,
            City: _city ?? string.Empty,
            Complement: _complement),
        Phone: TextFormat.OnlyDigits(Phone),
        IsWhatsapp: PhoneTypeIndex == 1,
        Email: Email!.Trim(),
        RestaurantId: _session.RestaurantId);

    private static ValidationResult? CheckDigits(string? value, int[] expectedLengths, string errorMessage)
        => expectedLengths.Contains(TextFormat.OnlyDigits(value).Length)
            ? ValidationResult.Success
            : new ValidationResult(errorMessage);
}
