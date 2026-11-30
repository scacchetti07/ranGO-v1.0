using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Extensions.DependencyInjection;
using MsBox.Avalonia.Enums;
using Rango.App.Helpers;
using Rango.App.ViewModels;
using Rango.Business.Models;

namespace Rango.App.Views;

public partial class SupplyView : UserControl
{
    private SupplyViewModel? ViewModel => DataContext as SupplyViewModel;

    public SupplyView()
    {
        InitializeComponent();
        // O ServiceProvider só é alcançável via FindResource depois que a view entra na árvore visual
        Loaded += async (_, _) => await LoadSuppliersAsync();

    }

    private async Task LoadSuppliersAsync()
    {
        // Sem popups no carregamento: lista vazia ou falha aparecem no estado vazio da própria tela
        // O DataContext herdado do HomeView não é nulo, por isso a checagem é pelo tipo do ViewModel
        if (ViewModel is null)
            DataContext = GetService<SupplyViewModel>();
        await ViewModel!.LoadSuppliersAsync();
    }

    private async void AddSupply_OnClick(object? sender, RoutedEventArgs e)
    {
        await OpenSupplyAddViewAsync(null, name =>
        {
            AddPopup.IsOpen = true;
            AddProdLabel.Content = "Novo Fornecedor Adicionado!";
            ContentAddTextBlock.Text = $"Fornecedor '{name}' foi adicionado com sucesso!";
        });
    }

    private async void EditSupply_OnClick(object? sender, RoutedEventArgs e)
    {
        var row = SupplyDataGrid.SelectedItems.Cast<SupplyDataGrid>().FirstOrDefault();
        var supplier = row is null ? null : ViewModel?.FindSupplier(row);
        if (supplier is null)
        {
            await WarnNoSelection();
            return;
        }

        await OpenSupplyAddViewAsync(supplier, name =>
        {
            AddPopup.IsOpen = true;
            AddProdLabel.Content = "Fornecedor Editado!";
            ContentAddTextBlock.Text = $"O Fornecedor '{name}' foi editado com sucesso!";
        });
    }

    private async void DeleteSupply_OnClick(object? sender, RoutedEventArgs e)
    {
        var row = SupplyDataGrid.SelectedItems.Cast<SupplyDataGrid>().FirstOrDefault();
        if (row is null || ViewModel is null)
        {
            await WarnNoSelection();
            return;
        }

        var confirm = await RangoWarn.CreateYesNo("Excluir fornecedor",
            $"Você realmente deseja excluir \"{row.Name}\" em definitivo?").ShowAsync();
        if (confirm == ButtonResult.No) return;

        var response = await ViewModel.DeleteAsync(row);
        if (!response.isValid)
        {
            await RangoWarn.Create("Erro ao excluir fornecedor", response.message, MessageBoxFlags.ERROR).ShowAsync();
            return;
        }

        DeletePopup.IsOpen = true;
        DeleteProdLabel.Content = "Fornecedor Removido!";
        ContentDeleteTextBlock.Text = $"O fornecedor '{row.Name}' foi removido com sucesso!";
    }

    private async Task OpenSupplyAddViewAsync(Suppliers? supplier, System.Action<string> onSaved)
    {
        SupplyAddView supplyAddView = new(GetService<SupplyAddViewModel>(), supplier)
        {
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ExtendClientAreaChromeHints = Avalonia.Platform.ExtendClientAreaChromeHints.NoChrome,
            ExtendClientAreaToDecorationsHint = true,
            CanResize = false,
            ShowInTaskbar = false,
            SizeToContent = SizeToContent.WidthAndHeight
        };
        supplyAddView.SupplyAdded += async name =>
        {
            onSaved(name);
            await LoadSuppliersAsync();
        };

        await supplyAddView.ShowDialog((Window)TopLevel.GetTopLevel(this)!);
    }

    private async void SendSupplyDeliverButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is null) return;

        // Só existe uma entrega por vez: a atual precisa ser encerrada antes de definir outra
        if (ViewModel.SupplierInDelivery is { } current)
        {
            var confirm = await RangoWarn.CreateYesNo("Entrega em andamento",
                $"O fornecedor \"{current.DisplayName}\" já está com uma entrega em andamento.\n" +
                "Deseja encerrá-la para definir uma nova entrega?").ShowAsync();
            if (confirm == ButtonResult.No) return;

            var finished = await ViewModel.FinishDeliveryAsync();
            if (!finished.isValid)
            {
                await RangoWarn.Create("Erro ao encerrar entrega", finished.message, MessageBoxFlags.ERROR).ShowAsync();
                return;
            }
        }

        var deliverView = new SendSupplyDeliverView(GetService<SendSupplyDeliverViewModel>());
        deliverView.DeliveryDeclared += async name =>
        {
            AddPopup.IsOpen = true;
            AddProdLabel.Content = "Entrega definida!";
            ContentAddTextBlock.Text = $"O fornecedor '{name}' foi definido como entrega.";
            await LoadSuppliersAsync();
        };
        await deliverView.ShowDialog((Window)TopLevel.GetTopLevel(this)!);
    }

    private static async Task WarnNoSelection()
        => await RangoWarn.Create("Nenhum fornecedor selecionado",
            "Selecione um fornecedor na tabela para continuar.", MessageBoxFlags.INFO).ShowAsync();

    private T GetService<T>() where T : notnull
        => ((ServiceProvider)this.FindResource(typeof(ServiceProvider))!).GetRequiredService<T>();
}
