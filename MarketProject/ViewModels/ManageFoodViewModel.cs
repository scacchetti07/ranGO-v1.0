using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Rango.App.ViewModels;

public partial class ManageFoodViewModel : ViewModelBase
{
    // Produto digitado no AutoComplete (ainda não confirmado com 'Enter')
    // TODO: Validar se o produto digitado existe no estoque (via IProductsService) e exibir o erro "Produto digitado não existe no estoque!".
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(ManageFoodViewModel), nameof(ValidateProductName))]
    private string? _productName;

    public static ValidationResult? ValidateProductName(string? productName, ValidationContext context)
        => string.IsNullOrEmpty(productName)
            ? ValidationResult.Success
            : new ValidationResult("Produto não foi adicionado. Clique 'Enter'");
}
