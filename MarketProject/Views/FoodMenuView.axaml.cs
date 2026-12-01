using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Extensions.DependencyInjection;
using MsBox.Avalonia.Enums;
using Rango.App.Controls;
using Rango.App.Helpers;
using Rango.App.ViewModels;
using Rango.Business.Models;

namespace Rango.App.Views;

/// <summary>Painel lateral do cardápio (aberto por "Ver Cardápio" na tela de pedidos).</summary>
public partial class FoodMenuView : UserControl
{
    /// <summary>Alteração no cardápio (título e mensagem do popup). Pedidos podem ter mudado (prato excluído).</summary>
    public event Action<string, string>? MenuChanged;

    private FoodMenuViewModel? ViewModel => DataContext as FoodMenuViewModel;

    public FoodMenuView()
    {
        InitializeComponent();
        AddHandler(FoodCard.EditRequestedEvent, OnEditRequested);
        AddHandler(FoodCard.DeleteRequestedEvent, OnDeleteRequested);
    }

    /// <summary>Carrega (ou recarrega) o cardápio. Chamado ao abrir o painel.</summary>
    public async Task LoadAsync()
    {
        if (ViewModel is null)
            DataContext = GetService<FoodMenuViewModel>();
        await ViewModel!.LoadAsync();
    }

    private async void AddFoodButton_OnClick(object? sender, RoutedEventArgs e)
    {
        await OpenManageFoodAsync(null, name =>
            MenuChanged?.Invoke("Novo Prato Adicionado!", $"O prato '{name}' foi adicionado ao cardápio!"));
    }

    private async void OnEditRequested(object? sender, DishRequestEventArgs e)
    {
        await OpenManageFoodAsync(e.Dish, name =>
            MenuChanged?.Invoke("Prato Editado!", $"O prato '{name}' foi atualizado com sucesso!"));
    }

    private async void OnDeleteRequested(object? sender, DishRequestEventArgs e)
    {
        if (ViewModel is null) return;

        var confirm = await RangoWarn.CreateYesNo("Excluir prato do cardápio",
            $"Você realmente deseja excluir \"{e.Dish.Name}\" do cardápio em definitivo?\n" +
            "Ele também será retirado dos pedidos que o contêm.").ShowAsync();
        if (confirm == ButtonResult.No) return;

        var response = await ViewModel.DeleteAsync(e.Dish);
        if (!response.isValid)
        {
            await RangoWarn.Create("Erro ao excluir prato", response.message, MessageBoxFlags.ERROR).ShowAsync();
            return;
        }

        await ViewModel.LoadAsync();
        MenuChanged?.Invoke("Prato Removido!", $"O prato '{e.Dish.Name}' foi removido do cardápio.");
    }

    private async Task OpenManageFoodAsync(Dishes? dish, Action<string> onSaved)
    {
        var view = new ManageFoodView(GetService<ManageFoodViewModel>(), dish)
        {
            Title = dish is null ? "Cadastro de Pratos - ranGO!" : "Editar Prato - ranGO!"
        };
        view.DishSaved += async name =>
        {
            await ViewModel!.LoadAsync();
            onSaved(name);
        };
        await view.ShowDialog((Window)TopLevel.GetTopLevel(this)!);
    }

    private T GetService<T>() where T : notnull
        => ((Microsoft.Extensions.DependencyInjection.ServiceProvider)this.FindResource(
            typeof(Microsoft.Extensions.DependencyInjection.ServiceProvider))!).GetRequiredService<T>();
}
