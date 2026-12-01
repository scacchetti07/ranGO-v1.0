using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform;
using Microsoft.Extensions.DependencyInjection;
using MsBox.Avalonia.Enums;
using Rango.App.Helpers;
using Rango.App.ViewModels;
using Rango.Business.Models;

namespace Rango.App.Views;

public partial class StorageView : UserControl
{
    private StorageViewModel? _vm => DataContext as StorageViewModel;

    public StorageView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadProductsAsync();
    }

    private async Task LoadProductsAsync()
    {
        if (_vm is null)
            DataContext = GetService<StorageViewModel>();
        await _vm!.LoadProductsAsync();
    }

    private async void RegisterProductButton(object? sender, RoutedEventArgs e)
    {
        if (!await _vm!.HasSuppliersAsync())
        {
            await RangoWarn.Create("Nenhum fornecedor cadastrado",
                "É necessário cadastrar um fornecedor antes de adicionar um produto ao estoque.\n" +
                "Acesse a aba de Fornecedores e cadastre um.", MessageBoxFlags.WARNING).ShowAsync();
            return;
        }

        await OpenProductAddViewAsync(null, name =>
            ShowAddPopup("Novo Produto Adicionado!", $"Produto '{name}' foi adicionado com sucesso!"));
    }

    private async void EditButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var product = GetSelectedProduct();
        if (product is null) return;

        await OpenProductAddViewAsync(product, name =>
            ShowAddPopup("Produto Editado!", $"O Produto '{name}' foi editado com sucesso!"));
    }

    private async void DeleteButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var row = ProductsDataGrid.SelectedItems.Cast<ProductDataGrid>().FirstOrDefault();
        if (row is null || _vm is null)
        {
            await WarnNoSelection();
            return;
        }

        var confirm = await RangoWarn.CreateYesNo("Excluir produto do estoque",
            $"Você realmente deseja excluir \"{row.Name}\" do estoque em definitivo?").ShowAsync();
        if (confirm == ButtonResult.No) return;

        var response = await _vm.DeleteAsync(row);
        if (!response.isValid)
        {
            await RangoWarn.Create("Erro ao excluir produto", response.message, MessageBoxFlags.ERROR).ShowAsync();
            return;
        }

        ShowDeletePopup("/Assets/Icons/SVG/IconRemove.svg", "Produto Removido!",
            $"O '{row.Name}' foi removido do estoque com sucesso!");
    }

    /// <summary>Quitar produto: dá baixa de uma quantidade no total em estoque.</summary>
    private async void RemoveProductButton(object? sender, RoutedEventArgs e)
    {
        var removeProductView = new RemoveProductView(GetService<RemoveProductViewModel>())
        {
            Title = "Quitar Produto",
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ExtendClientAreaChromeHints = ExtendClientAreaChromeHints.NoChrome,
            ExtendClientAreaToDecorationsHint = true,
            CanResize = false,
            ShowInTaskbar = false,
        };
        removeProductView.ProductWrittenOff += async product =>
        {
            ShowDeletePopup("/Assets/Icons/SVG/IconDeleteTotal.svg", "Total do produto quitado!",
                $"O total do '{product.Name}' foi atualizado no sistema.");
            await LoadProductsAsync();
        };
        await removeProductView.ShowDialog(GetOwnerWindow());
    }

    private async Task OpenProductAddViewAsync(Products? product, System.Action<string> onSaved)
    {
        ProductAddView productAddView = new(GetService<ProductAddViewModel>(), product)
        {
            Title = "Cadastro de Produtos",
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ExtendClientAreaChromeHints = ExtendClientAreaChromeHints.NoChrome,
            ExtendClientAreaToDecorationsHint = true,
            CanResize = false,
            ShowInTaskbar = false,
            SizeToContent = SizeToContent.WidthAndHeight
        };
        productAddView.ProductAdded += async saved =>
        {
            onSaved(saved.Name);
            await LoadProductsAsync();
        };
        await productAddView.ShowDialog(GetOwnerWindow());
    }

    private Products? GetSelectedProduct()
    {
        var row = ProductsDataGrid.SelectedItems.Cast<ProductDataGrid>().FirstOrDefault();
        var product = row is null ? null : _vm?.FindProduct(row);
        if (product is null)
            _ = WarnNoSelection();
        return product;
    }

    private static async Task WarnNoSelection()
        => await RangoWarn.Create("Nenhum produto selecionado",
            "Selecione um produto na tabela para continuar.", MessageBoxFlags.INFO).ShowAsync();

    private void ShowAddPopup(string title, string message)
    {
        AddPopup.IsOpen = true;
        AddProdLabel.Content = title;
        ContentAddTextBlock.Text = message;
    }

    private void ShowDeletePopup(string iconPath, string title, string message)
    {
        DeletePopup.IsOpen = true;
        IconDeleteProd.Path = iconPath;
        DeleteProdLabel.Content = title;
        ContentDeleteTextBlock.Text = message;
    }

    private Window GetOwnerWindow() => (Window)TopLevel.GetTopLevel(this)!;

    private T GetService<T>() where T : notnull
        => ((ServiceProvider)this.FindResource(typeof(ServiceProvider))!).GetRequiredService<T>();
}
