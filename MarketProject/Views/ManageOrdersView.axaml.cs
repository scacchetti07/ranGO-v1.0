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

namespace Rango.App.Views;

/// <summary>Cadastro e edição de pedidos.</summary>
public partial class ManageOrdersView : Window
{
    /// <summary>Disparado quando o pedido foi salvo, com a mensagem para o popup.</summary>
    public event Action<string>? OrderSaved;

    /// <summary>Disparado quando o pedido foi excluído, com a mensagem para o popup.</summary>
    public event Action<string>? OrderDeleted;

    private ManageOrderViewModel ViewModel => (DataContext as ManageOrderViewModel)!;

    /// <summary>Construtor sem parâmetros, necessário para o designer do Avalonia.</summary>
    public ManageOrdersView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Abre o cadastro/edição (ou a visualização, quando o ViewModel está em modo somente leitura).
    /// O TextBox interno do AutoCompleteBox é ligado ao DishName para validar o prato enquanto se digita,
    /// pois o Text do AutoCompleteBox só atualiza ao perder o foco.
    /// </summary>
    public ManageOrdersView(ManageOrderViewModel viewModel) : this()
    {
        DataContext = viewModel;
        this.ResponsiveWindow();

        if (viewModel.IsReadOnly)
            FoodDescriptionTextBox.Watermark = "Sem detalhes";

        TableNumberTextBox.AddHandler(TextInputEvent, PreviewDigits, RoutingStrategies.Tunnel);
        FoodsAutoCompleteBox.AddHandler(KeyDownEvent, FoodsAutoComplete_OnTabPressed, RoutingStrategies.Tunnel);

        FoodsAutoCompleteBox.Loaded += (_, _) =>
        {
            var textBox = FoodsAutoCompleteBox.GetTemplateChildren().OfType<TextBox>().FirstOrDefault();
            textBox?.Bind(TextBox.TextProperty, new Binding
            {
                Path = nameof(ManageOrderViewModel.DishName),
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });
        };

        viewModel.SelectedDishes.CollectionChanged += OnSelectedDishesChanged;
        viewModel.Saved += OnSaved;
        viewModel.Deleted += OnDeleted;
        viewModel.Failed += OnFailed;
        Closed += (_, _) =>
        {
            viewModel.SelectedDishes.CollectionChanged -= OnSelectedDishesChanged;
            viewModel.Saved -= OnSaved;
            viewModel.Deleted -= OnDeleted;
            viewModel.Failed -= OnFailed;
        };

        Opened += async (_, _) =>
        {
            await viewModel.LoadAsync();
            RenderTags();
            if (viewModel.CanEdit)
                TableNumberTextBox.Focus();
        };
    }

    private void OnSaved(string message)
    {
        OrderSaved?.Invoke(message);
        Close();
    }

    private void OnDeleted(string message)
    {
        OrderDeleted?.Invoke(message);
        Close();
    }

    private async void OnFailed(string message)
        => await RangoWarn.Create("Erro ao salvar o pedido", message, MessageBoxFlags.ERROR).ShowAsync();

    private void PreviewDigits(object? sender, TextInputEventArgs e)
        => e.Handled = !Regex.IsMatch(e.Text!, @"^[0-9]+$");

    #region Pratos

    /// <summary>Tab completa com o primeiro prato que corresponde ao texto digitado.</summary>
    private void FoodsAutoComplete_OnTabPressed(object? sender, KeyEventArgs e)
    {
        if (sender is not AutoCompleteBox autoComplete) return;
        if (e.Key != Key.Tab || string.IsNullOrWhiteSpace(autoComplete.Text)) return;

        var item = ViewModel.AvailableDishNames
            .FirstOrDefault(name => name.Contains(autoComplete.Text, StringComparison.CurrentCultureIgnoreCase));
        if (item is null) return;

        autoComplete.Text = item;
        autoComplete.CaretIndex = item.Length;
        e.Handled = true;
    }

    private void FoodsAutoCompleteBox_OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        if (ViewModel.TryAddDish(FoodsAutoCompleteBox.Text))
            FoodsAutoCompleteBox.Text = string.Empty;
    }

    private void OnSelectedDishesChanged(object? sender, NotifyCollectionChangedEventArgs e) => RenderTags();

    private void RenderTags()
    {
        TagContentStackPanel.Children.Clear();
        foreach (var dish in ViewModel.SelectedDishes)
            TagContentStackPanel.Children.Add(GenereteAutoCompleteTag(dish));
    }

    private Border GenereteAutoCompleteTag(DishOption dish)
    {
        Label label = new() { Content = $"{dish.Name} · {MoneyText.Format(dish.Price)}" };
        Image image = new();
        StackPanel stackPanel = new() { Children = { label, image } };

        var border = new Border { Child = stackPanel, Classes = { "AutoCompleteTag" } };
        if (ViewModel.IsReadOnly)
        {
            image.IsVisible = false;
            border.Cursor = Cursor.Default;
            return border;
        }

        ToolTip.SetTip(border, "Clique para remover");
        border.PointerPressed += (_, _) => ViewModel.RemoveDish(dish);
        return border;
    }

    #endregion

    private void ReturnButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (!ViewModel.HasUnsavedData || ViewModel.IsEditMode)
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

    /// <summary>Botão secundário: "Limpar" no cadastro e "Excluir" na edição.</summary>
    private async void SecondaryButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (!ViewModel.IsEditMode)
        {
            var clear = await RangoWarn.CreateYesNo("Limpar campos...",
                "Você realmente deseja limpar todos os campos?").ShowAsync();
            if (clear == ButtonResult.Yes)
                ViewModel.Clear();
            return;
        }

        var confirm = await RangoWarn.CreateYesNo("Excluir pedido",
            "Você realmente deseja excluir este pedido em definitivo?").ShowAsync();
        if (confirm == ButtonResult.No) return;

        var response = await ViewModel.DeleteAsync();
        if (!response.isValid)
            await RangoWarn.Create("Erro ao excluir o pedido", response.message, MessageBoxFlags.ERROR).ShowAsync();
    }
}
