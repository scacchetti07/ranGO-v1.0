using System;
using System.Collections.Specialized;
using System.Linq;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using MsBox.Avalonia.Enums;
using Rango.App.Extensions;
using Rango.App.Helpers;
using Rango.App.ViewModels;
using Rango.Business.Models;

namespace Rango.App.Views;

/// <summary>Cadastro, edição e visualização (somente leitura) de pratos.</summary>
public partial class ManageFoodView : Window
{
    /// <summary>Disparado quando o prato foi salvo, com o nome do prato.</summary>
    public event Action<string>? DishSaved;

    private ManageFoodViewModel ViewModel => (DataContext as ManageFoodViewModel)!;

    /// <summary>Necessário para o designer do Avalonia.</summary>
    public ManageFoodView()
    {
        InitializeComponent();
    }

    /// <param name="dish">Prato a editar; null para cadastrar um novo.</param>
    /// <param name="readOnly">Abre em modo visualização (ex.: pelo Dashboard).</param>
    public ManageFoodView(ManageFoodViewModel viewModel, Dishes? dish = null, bool readOnly = false) : this()
    {
        if (dish is not null)
            viewModel.PrepareEdit(dish, readOnly);

        DataContext = viewModel;
        this.ResponsiveWindow();

        if (readOnly)
            TitleFoodManage.Foreground = Brush.Parse("#D87249");

        PriceTextBox.AddHandler(TextInputEvent, PreviewPriceChanged, RoutingStrategies.Tunnel);
        ProductsAutoCompleteBox.AddHandler(KeyDownEvent, ProductsAutoComplete_OnTabPressed, RoutingStrategies.Tunnel);
        PhotoDropArea.AddHandler(DragDrop.DragOverEvent, OnPhotoDragOver);
        PhotoDropArea.AddHandler(DragDrop.DropEvent, OnPhotoDrop);

        ProductsAutoCompleteBox.Loaded += (_, _) =>
        {
            var textBox = ProductsAutoCompleteBox.GetTemplateChildren().OfType<TextBox>().FirstOrDefault();
            textBox?.Bind(TextBox.TextProperty, new Binding
            {
                Path = nameof(ManageFoodViewModel.ProductName),
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });
        };

        viewModel.SelectedProducts.CollectionChanged += OnSelectedProductsChanged;
        viewModel.Saved += OnSaved;
        viewModel.Failed += OnFailed;
        Closed += (_, _) =>
        {
            viewModel.SelectedProducts.CollectionChanged -= OnSelectedProductsChanged;
            viewModel.Saved -= OnSaved;
            viewModel.Failed -= OnFailed;
            viewModel.Discard();
        };

        Opened += async (_, _) =>
        {
            await viewModel.LoadAsync();
            RenderTags();
        };
    }

    private void OnSaved(string name)
    {
        DishSaved?.Invoke(name);
        Close();
    }

    private async void OnFailed(string message)
    {
        var title = ViewModel.IsEditMode ? "Erro ao editar o prato" : "Erro ao cadastrar o prato";
        await RangoWarn.Create(title, message, MessageBoxFlags.ERROR).ShowAsync();
    }

    /// <summary>Preço no formato brasileiro: dígitos, separador de milhar (.) e decimal (,).</summary>
    private void PreviewPriceChanged(object? sender, TextInputEventArgs e)
        => e.Handled = !Regex.IsMatch(e.Text!, @"^[0-9.,]+$");

    #region Ingredientes

    /// <summary>Tab completa com o primeiro produto que corresponde ao texto digitado.</summary>
    private void ProductsAutoComplete_OnTabPressed(object? sender, KeyEventArgs e)
    {
        if (sender is not AutoCompleteBox autoComplete) return;
        if (e.Key != Key.Tab || string.IsNullOrWhiteSpace(autoComplete.Text)) return;

        var item = ViewModel.AvailableProductNames
            .FirstOrDefault(name => name.Contains(autoComplete.Text, StringComparison.CurrentCultureIgnoreCase));
        if (item is null) return;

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

    private Border GenereteAutoCompleteTag(IngredientOption product)
    {
        Label label = new() { Content = product.Name };
        Image image = new();
        StackPanel stackPanel = new() { Children = { label, image } };

        var border = new Border { Child = stackPanel, Classes = { "AutoCompleteTag" } };
        if (!ViewModel.IsReadOnly)
        {
            ToolTip.SetTip(border, "Clique para remover");
            border.PointerPressed += (_, _) => ViewModel.RemoveProduct(product);
        }
        return border;
    }

    #endregion

    #region Foto

    private async void AddImageProduct_OnClick(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = false,
            Title = "Selecione a foto do prato",
            FileTypeFilter =
            [
                new FilePickerFileType("Imagens (.png, .jpg)") { Patterns = ["*.png", "*.jpg", "*.jpeg", "*.webp"] }
            ]
        });

        var path = files.FirstOrDefault()?.TryGetLocalPath();
        if (path is not null)
            await ViewModel.SetPhotoAsync(path);
    }

#pragma warning disable CS0618
    private void OnPhotoDragOver(object? sender, DragEventArgs e)
    {
        e.DragEffects = ViewModel.CanEdit && e.Data.Contains(DataFormats.Files)
            ? DragDropEffects.Copy
            : DragDropEffects.None;
    }

    private async void OnPhotoDrop(object? sender, DragEventArgs e)
    {
        if (!ViewModel.CanEdit) return;
        var path = e.Data.GetFiles()?.FirstOrDefault()?.TryGetLocalPath();
        if (path is not null)
            await ViewModel.SetPhotoAsync(path);
    }
#pragma warning restore CS0618

    #endregion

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
                "Ainda existem dados escritos nos campos de cadastro,\nQuer realmente sair do cadastro?").ShowAsync();
            if (result == ButtonResult.Yes) Close();
        }, DispatcherPriority.Background);
    }

    private async void ClearTextBoxButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var result = await RangoWarn.CreateYesNo("Limpar campos...",
            "Você realmente deseja limpar todos os campos?").ShowAsync();
        if (result == ButtonResult.Yes)
            ViewModel.Clear();
    }
}
