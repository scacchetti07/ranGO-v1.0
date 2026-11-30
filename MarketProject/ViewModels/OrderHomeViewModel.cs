using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using Rango.App.Controls;
using Rango.Business.Models;
using Rango.Business.Enums;
namespace Rango.App.ViewModels;

public partial class OrderHomeViewModel : ViewModelBase
{
    // TODO: Criar OrderToCard(Orders) -> OrderCards (garçom, 2 últimos pratos + contador, mesa, Id e status).
    // TODO: Criar FoodToCard(Dishes) -> FoodCard (nome, 1º ingrediente + contador, preço e foto).
    // TODO: Controlar o status do pedido em edição e se a tela está em modo de edição (usado por ManageOrdersView/OrderHomeView).

    // Prato digitado no AutoComplete do ManageOrdersView (ainda não confirmado com 'Enter')
    // TODO: Validar se o prato digitado existe no cardápio e exibir o erro "Prato digitado não se encontra no cardápio!".
    [ObservableProperty]
    [NotifyDataErrorInfo]
    [CustomValidation(typeof(OrderHomeViewModel), nameof(ValidateFoodName))]
    private string? _foodName;

    public static ValidationResult? ValidateFoodName(string? foodName, ValidationContext context)
        => string.IsNullOrEmpty(foodName)
            ? ValidationResult.Success
            : new ValidationResult("O Prato especificado não foi adicionado. Pressione 'Enter'");
}