using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using MsBox.Avalonia.Enums;
using Rango.App.Helpers;
using Rango.App.ViewModels;

namespace Rango.App.Views;

public partial class SendSupplyDeliverView : Window
{
    /// <summary>Disparado após declarar a entrega, com o nome do fornecedor.</summary>
    public event Action<string>? DeliveryDeclared;

    private SendSupplyDeliverViewModel ViewModel => (DataContext as SendSupplyDeliverViewModel)!;

    /// <summary>Necessário para o designer do Avalonia.</summary>
    public SendSupplyDeliverView()
    {
        InitializeComponent();
    }

    public SendSupplyDeliverView(SendSupplyDeliverViewModel viewModel) : this()
    {
        DataContext = viewModel;
        SupplyNameAutoCompleteBox.AddHandler(KeyDownEvent, SupplyAutoComplete_OnTabPressed, RoutingStrategies.Tunnel);

        viewModel.DeliveryDeclared += OnDeliveryDeclared;
        viewModel.DeclareFailed += OnDeclareFailed;
        Closed += (_, _) =>
        {
            viewModel.DeliveryDeclared -= OnDeliveryDeclared;
            viewModel.DeclareFailed -= OnDeclareFailed;
        };

        Opened += async (_, _) => await viewModel.LoadSuppliersAsync();
    }

    private void OnDeliveryDeclared(string supplierName)
    {
        DeliveryDeclared?.Invoke(supplierName);
        Close();
    }

    private async void OnDeclareFailed(string message)
        => await RangoWarn.Create("Não foi possível definir a entrega", message, MessageBoxFlags.ERROR).ShowAsync();

    /// <summary>Tab completa com o primeiro fornecedor que corresponde ao texto digitado.</summary>
    private void SupplyAutoComplete_OnTabPressed(object? sender, KeyEventArgs e)
    {
        if (sender is not AutoCompleteBox autoComplete) return;
        if (e.Key != Key.Tab || string.IsNullOrWhiteSpace(autoComplete.Text)) return;

        var item = ViewModel.SupplierNames
            .FirstOrDefault(name => name.Contains(autoComplete.Text, StringComparison.CurrentCultureIgnoreCase));
        if (item is null) return;

        autoComplete.Text = item;
        autoComplete.CaretIndex = item.Length;
        e.Handled = true;
    }

    private void ReturnButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (!ViewModel.HasUnsavedData)
        {
            Close();
            return;
        }

        Dispatcher.UIThread.Post(async () =>
        {
            var result = await RangoWarn.CreateYesNo("Dados ainda digitados.",
                "Ainda existem dados escritos nos campos \nRealmente deseja sair desta tela?").ShowAsync();
            if (result == ButtonResult.Yes) Close();
        }, DispatcherPriority.Background);
    }
}
