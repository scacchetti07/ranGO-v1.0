using System;
using System.Collections.Specialized;
using System.Linq;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using MsBox.Avalonia.Enums;
using Rango.App.Extensions;
using Rango.App.Helpers;
using Rango.App.ViewModels;
using Rango.Business.DTOs.Products;
using Rango.Business.Models;

namespace Rango.App.Views;

public partial class SupplyAddView : Window
{
    public delegate void SupplyAddedDelegate(string supplierName);

    public event SupplyAddedDelegate? SupplyAdded;

    private SupplyAddViewModel ViewModel => (DataContext as SupplyAddViewModel)!;

    // Necessário para o designer do Avalonia
    public SupplyAddView()
    {
        InitializeComponent();
    }

    public SupplyAddView(SupplyAddViewModel viewModel, Suppliers? selectedSupply = null) : this()
    {
        DataContext = viewModel;
        this.ResponsiveWindow();

        DateLimitTextBox.AddHandler(TextInputEvent, PreviewTextChanged, RoutingStrategies.Tunnel);
        ProductsAutoCompleteBox.AddHandler(KeyDownEvent, ProductsAutoComplete_OnTabPressed, RoutingStrategies.Tunnel);

        // Valida o produto enquanto digita (o Text do AutoCompleteBox só atualiza ao perder o foco)
        ProductsAutoCompleteBox.Loaded += (_, _) =>
        {
            var textBox = ProductsAutoCompleteBox.GetTemplateChildren().OfType<TextBox>().Single();
            textBox.Bind(TextBox.TextProperty, new Binding
            {
                Path = nameof(SupplyAddViewModel.ProductName),
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });
        };

        viewModel.SelectedProducts.CollectionChanged += OnSelectedProductsChanged;
        viewModel.SupplierSaved += OnSupplierSaved;
        viewModel.SaveFailed += OnSaveFailed;
        Closed += (_, _) =>
        {
            viewModel.SelectedProducts.CollectionChanged -= OnSelectedProductsChanged;
            viewModel.SupplierSaved -= OnSupplierSaved;
            viewModel.SaveFailed -= OnSaveFailed;
        };

        if (selectedSupply is not null)
        {
            SupplyAddTitle.Text = "Edição de Fornecedor";
            viewModel.LoadForEdit(selectedSupply);
            RenderTags();
        }

        Opened += async (_, _) => await viewModel.LoadProductsAsync();
    }

    private void OnSupplierSaved(string supplierName)
    {
        SupplyAdded?.Invoke(supplierName);
        Close();
    }

    private async void OnSaveFailed(string message)
    {
        var title = ViewModel.IsEditMode ? "Erro ao editar fornecedor" : "Erro ao cadastrar fornecedor";
        await RangoWarn.Create(title, message, MessageBoxFlags.ERROR).ShowAsync();
    }

    private void PreviewTextChanged(object? sender, TextInputEventArgs e)
    {
        Regex regex = new(@"^[0-9]+$");
        e.Handled = !regex.IsMatch(e.Text!);
    }

    // Tab completa o produto com o primeiro item que corresponde ao texto digitado
    private void ProductsAutoComplete_OnTabPressed(object? sender, KeyEventArgs e)
    {
        if (sender is not AutoCompleteBox autoComplete)
            return;
        if (e.Key != Key.Tab || string.IsNullOrWhiteSpace(autoComplete.Text))
            return;

        var item = ViewModel.AvailableProductNames
            .FirstOrDefault(name => name.Contains(autoComplete.Text, StringComparison.CurrentCultureIgnoreCase));
        if (item is null)
            return;

        autoComplete.Text = item;
        autoComplete.CaretIndex = item.Length;
        e.Handled = true;
    }

    private void ProductsAutoCompleteBox_OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;

        if (ViewModel.TryAddProduct(ProductsAutoCompleteBox.Text))
            ProductsAutoCompleteBox.Text = string.Empty;
    }

    private void OnSelectedProductsChanged(object? sender, NotifyCollectionChangedEventArgs e) => RenderTags();

    private void RenderTags()
    {
        TagContentStackPanel.Children.Clear();
        foreach (var product in ViewModel.SelectedProducts)
            TagContentStackPanel.Children.Add(GenereteAutoCompleteTag(product));
    }

    private Border GenereteAutoCompleteTag(ProductToSupplierDto product)
    {
        Label label = new() { Content = product.Name };
        Image image = new();
        StackPanel stackPanel = new() { Children = { label, image } };

        var border = new Border
        {
            Child = stackPanel,
            Classes = { "AutoCompleteTag" }
        };
        // Clicar na tag desvincula o produto
        border.PointerPressed += (_, _) => ViewModel.RemoveProduct(product);
        return border;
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
            var checkMsgBox = RangoWarn.CreateYesNo("Dados ainda digitados.",
                "Ainda existem dados escritos nos campos de cadastro,\nQuer realmente sair do cadastro?");
            var result = await checkMsgBox.ShowAsync();
            if (result == ButtonResult.Yes) Close();
        }, DispatcherPriority.Background);
    }

    private async void CleanText_OnClick(object? sender, RoutedEventArgs e)
    {
        var clearMessageBox = RangoWarn.CreateYesNo("Limpar campos...", "Você realmente deseja limpar todos os campos de texto?");

        var res = await clearMessageBox.ShowAsync();
        if (res == ButtonResult.No) return;

        ViewModel.Clear();
    }

    private void PhoneType_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (PhoneMaskedTextBox == null) return;

        PhoneMaskedTextBox.Mask = PhoneType.SelectedIndex == 0
            ? "(00) 0000-0000"
            : "(00) 00000-0000";
    }
}
