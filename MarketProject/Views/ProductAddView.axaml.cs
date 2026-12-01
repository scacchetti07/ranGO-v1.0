using System;
using System.Linq;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using MsBox.Avalonia.Enums;
using Rango.App.Extensions;
using Rango.App.Helpers;
using Rango.App.ViewModels;
using Rango.Business.DTOs.Products;
using Rango.Business.DTOs.Suppliers;
using Rango.Business.Models;

namespace Rango.App.Views;

public partial class ProductAddView : Window
{
    public delegate void ProductAddedDelegate(ProductDto product);
    public event ProductAddedDelegate? ProductAdded;

    private ProductAddViewModel ViewModel => (DataContext as ProductAddViewModel)!;

    /// <summary>Necessário para o designer do Avalonia.</summary>
    public ProductAddView()
    {
        InitializeComponent();
    }

    public ProductAddView(ProductAddViewModel viewModel, Products? selectedProduct = null) : this()
    {
        DataContext = viewModel;
        this.ResponsiveWindow();

        GtinTextBox.AddHandler(TextInputEvent, PreviewTextChanged, RoutingStrategies.Tunnel);
        QuantityTextBox.AddHandler(TextInputEvent, PreviewTextChanged, RoutingStrategies.Tunnel);
        PriceTextBox.AddHandler(TextInputEvent, PreviewPriceChanged, RoutingStrategies.Tunnel);
        SupplyAutoCompleteBox.AddHandler(KeyDownEvent, SupplyAutoComplete_OnTabPressed, RoutingStrategies.Tunnel);

        viewModel.ProductSaved += OnProductSaved;
        viewModel.SaveFailed += OnSaveFailed;
        Closed += (_, _) =>
        {
            viewModel.ProductSaved -= OnProductSaved;
            viewModel.SaveFailed -= OnSaveFailed;
        };

        if (selectedProduct is not null)
            viewModel.LoadForEdit(selectedProduct);
        else
            Opened += async (_, _) => await viewModel.LoadSuppliersAsync();
    }

    private void OnProductSaved(ProductDto product)
    {
        ProductAdded?.Invoke(product);
        Close();
    }

    private async void OnSaveFailed(string message)
    {
        var errorMsgBox = RangoWarn.Create("Erro ao cadastrar o produto no estoque!", message, MessageBoxFlags.ERROR);
        await errorMsgBox.ShowAsync();
    }

    private void PreviewTextChanged(object sender, TextInputEventArgs e)
    {
        Regex regex = new(@"^[0-9]+$");
        e.Handled = !regex.IsMatch(e.Text!);
    }

    /// <summary>Preço no formato brasileiro: dígitos, separador de milhar (.) e decimal (,).</summary>
    private void PreviewPriceChanged(object? sender, TextInputEventArgs e)
    {
        Regex regex = new(@"^[0-9.,]+$");
        e.Handled = !regex.IsMatch(e.Text!);
    }

    /// <summary>Tab completa o fornecedor com o primeiro item que corresponde ao texto digitado.</summary>
    private void SupplyAutoComplete_OnTabPressed(object? sender, KeyEventArgs e)
    {
        if (sender is not AutoCompleteBox autoComplete)
            return;
        if (e.Key != Key.Tab || string.IsNullOrWhiteSpace(autoComplete.Text))
            return;

        var supplier = autoComplete.ItemsSource?
            .OfType<SupplierListDto>()
            .FirstOrDefault(s => s.DisplayName.Contains(autoComplete.Text, StringComparison.CurrentCultureIgnoreCase));
        if (supplier is null)
            return;

        autoComplete.SelectedItem = supplier;
        autoComplete.CaretIndex = autoComplete.Text?.Length ?? 0;
        e.Handled = true;
    }

    private void ReturnButton(object sender, RoutedEventArgs e)
    {
        if (!ViewModel.HasUnsavedData)
        {
            Close();
            return;
        }

        Dispatcher.UIThread.Post(async () =>
        {
            var checkMsgBox = RangoWarn.CreateYesNo("Dados ainda digitados.", "Ainda existem dados escritos nos campos de cadastro,\nDeseja realmente sair?");
            var result = await checkMsgBox.ShowAsync();
            if (result == ButtonResult.Yes) Close();
        }, DispatcherPriority.Background);
    }

    private async void CleanTextBoxButton(object sender, RoutedEventArgs e)
    {
        var clearMessageBox = RangoWarn.CreateYesNo("Limpar campos...", "Você realmente deseja limpar todos os campos de texto?");

        var res = await clearMessageBox.ShowAsync();
        if (res == ButtonResult.No) return;

        ViewModel.Clear();
    }
}
