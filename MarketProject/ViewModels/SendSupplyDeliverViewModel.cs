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
using Rango.Business.Enums;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;

namespace Rango.App.ViewModels;

/// <summary>Declara a entrega (pedido em trânsito) de um fornecedor do restaurante.</summary>
public partial class SendSupplyDeliverViewModel : ViewModelBase
{
    private readonly ISupplierServices _supplierServices;
    private readonly IUserSession _session;
    private List<Suppliers> _suppliers = [];

    /// <summary>Disparado após declarar a entrega, com o nome do fornecedor.</summary>
    public event Action<string>? DeliveryDeclared;

    /// <summary>Disparado quando a declaração falha, com a mensagem para o usuário.</summary>
    public event Action<string>? DeclareFailed;

    public ObservableCollection<string> SupplierNames { get; } = [];

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(SendSupplyDeliverViewModel), nameof(ValidateSupplierName))]
    private string? _supplierName;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DeadlineText), nameof(CnpjText))]
    private Suppliers? _selectedSupplier;

    public string DeadlineText => SelectedSupplier is null ? string.Empty : $"{SelectedSupplier.Deadline} dias";

    public string CnpjText => SelectedSupplier is null ? string.Empty : TextFormat.Cnpj(SelectedSupplier.Cnpj);

    public bool HasUnsavedData => !string.IsNullOrWhiteSpace(SupplierName);

    public SendSupplyDeliverViewModel(ISupplierServices supplierServices, IUserSession session)
    {
        _supplierServices = supplierServices;
        _session = session;
    }

    /// <summary>Carrega os fornecedores que podem receber uma entrega (os que já não estão em trânsito).</summary>
    public async Task LoadSuppliersAsync()
    {
        var response = await _supplierServices.FindAll(_session.RestaurantId);
        if (!response.isValid)
        {
            DeclareFailed?.Invoke(response.message);
            return;
        }

        _suppliers = (response.data ?? []).Where(s => s.Status != SupplierStatus.IN_TRANSIT).ToList();
        SupplierNames.Clear();
        foreach (var name in _suppliers.Select(s => s.DisplayName ?? string.Empty).Distinct())
            SupplierNames.Add(name);
    }

    partial void OnSupplierNameChanged(string? value)
    {
        SelectedSupplier = _suppliers.FirstOrDefault(s =>
            string.Equals(s.DisplayName, value?.Trim(), StringComparison.CurrentCultureIgnoreCase));
        // O setter valida antes do OnXChanged: revalida com o fornecedor já selecionado
        ValidateProperty(value, nameof(SupplierName));
    }

    public static ValidationResult? ValidateSupplierName(string? name, ValidationContext context)
    {
        if (string.IsNullOrWhiteSpace(name))
            return new ValidationResult("Selecione um fornecedor.");

        return ((SendSupplyDeliverViewModel)context.ObjectInstance).SelectedSupplier is null
            ? new ValidationResult("Fornecedor não encontrado!")
            : ValidationResult.Success;
    }

    [RelayCommand]
    private async Task DeclareAsync()
    {
        ValidateAllAndShowErrors();
        if (HasErrors || SelectedSupplier is null)
        {
            DeclareFailed?.Invoke("Selecione um fornecedor cadastrado para definir a entrega.");
            return;
        }

        var response = await _supplierServices.DeclareDelivery(SelectedSupplier.Id, _session.RestaurantId);
        if (!response.isValid)
        {
            DeclareFailed?.Invoke(response.message);
            return;
        }

        DeliveryDeclared?.Invoke(SelectedSupplier.DisplayName ?? string.Empty);
    }
}
