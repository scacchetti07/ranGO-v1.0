using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Microsoft.Extensions.DependencyInjection;
using MsBox.Avalonia.Enums;
using Rango.App.Controls;
using Rango.App.Helpers;
using Rango.App.ViewModels;
using Rango.Business.Enums;
using Rango.Business.Models;

namespace Rango.App.Views;

/// <summary>Tela de pedidos: abas por status, busca, cadastro/edição e painel do cardápio.</summary>
public partial class OrderHomeView : UserControl
{
    private const double CardSlotWidth = 479 + 24;

    private Button? _selectedTab;
    private bool _isMenuOpen;

    private OrderHomeViewModel? ViewModel => DataContext as OrderHomeViewModel;

    /// <summary>
    /// Liga os eventos dos cards e do painel do cardápio. Alterar um prato recarrega os pedidos
    /// (o total dos pedidos abertos pode mudar), e a tela recarrega sempre que volta a ser exibida.
    /// </summary>
    public OrderHomeView()
    {
        InitializeComponent();
        SelectTab(AllOrdersButton);

        AddHandler(OrderCards.EditRequestedEvent, OnEditOrderRequested);
        AddHandler(OrderCards.ViewRequestedEvent, OnViewOrderRequested);
        AddHandler(OrderCards.AdvanceStatusRequestedEvent, OnAdvanceStatusRequested);

        OrderCardsPanel.SizeChanged += (_, e) => UpdateCardColumns(e.NewSize.Width);

        FoodMenuView.ExitButton.Click += (_, _) => CloseFoodMenu();
        FoodMenuView.MenuChanged += async (title, message) =>
        {
            ShowAddPopup(title, message);
            await ViewModel!.LoadAsync();
        };

        Loaded += async (_, _) => await LoadAsync();
    }

    /// <summary>
    /// Resolve o ViewModel pelo tipo (o DataContext herdado do HomeView não é nulo) e carrega os pedidos
    /// e, se aberto, o cardápio.
    /// </summary>
    private async Task LoadAsync()
    {
        if (ViewModel is null)
            DataContext = GetService<OrderHomeViewModel>();
        await ViewModel!.LoadAsync();
        if (_isMenuOpen)
            await FoodMenuView.LoadAsync();
    }

    #region Abas de status

    private void StatusTab_OnClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button tab || ViewModel is null) return;
        SelectTab(tab);

        ViewModel.StatusFilter = tab.Name switch
        {
            nameof(NewOrdersButton) => OrderStatusEnum.NEW,
            nameof(PreparingOrdersButton) => OrderStatusEnum.PREPARING,
            nameof(InAttendanceOrdersButton) => OrderStatusEnum.IN_ATTENDEMENT,
            nameof(ClosedOrdersButton) => OrderStatusEnum.CLOSED,
            _ => null
        };
    }

    private void SelectTab(Button tab)
    {
        _selectedTab?.Classes.Remove("IsSelected");
        OrderCardsPanel.Classes.Remove("AnimationOrderTransition");

        _selectedTab = tab;
        _selectedTab.Classes.Add("IsSelected");
        OrderCardsPanel.Classes.Add("AnimationOrderTransition");
    }

    /// <summary>
    /// Ajusta quantos cards cabem por linha na largura disponível: a grade ocupa toda a tela com o
    /// cardápio fechado e se reorganiza quando o painel do cardápio entra.
    /// </summary>
    private void UpdateCardColumns(double width)
    {
        if (OrderCardsPanel.ItemsPanelRoot is UniformGrid grid)
            grid.Columns = Math.Max(1, (int)(width / CardSlotWidth));
    }

    #endregion

    #region Pedidos

    private async void AddOrder_OnClick(object? sender, RoutedEventArgs e)
    {
        await OpenManageOrderAsync(null);
    }

    private async void OnEditOrderRequested(object? sender, OrderRequestEventArgs e)
    {
        var order = ViewModel?.FindOrder(e.Order.Id);
        if (order is null) return;
        await OpenManageOrderAsync(order);
    }

    private async void OnViewOrderRequested(object? sender, OrderRequestEventArgs e)
    {
        var order = ViewModel?.FindOrder(e.Order.Id);
        if (order is null) return;
        await OpenManageOrderAsync(order, readOnly: true);
    }

    private async void OnAdvanceStatusRequested(object? sender, OrderRequestEventArgs e)
    {
        if (ViewModel is null) return;

        var response = await ViewModel.AdvanceStatusAsync(e.Order.Id);
        if (!response.isValid || response.data is null)
        {
            (e.Source as Visual)?.FindAncestorOfType<OrderCards>(includeSelf: true)?.ResetStatusButton();
            await RangoWarn.Create("Erro ao atualizar o pedido", response.message, MessageBoxFlags.ERROR).ShowAsync();
            return;
        }

        ShowAddPopup("Status atualizado!",
            $"Pedido {e.Order.Code} agora está: {OrderStatusStyle.Label(response.data.Status)}.");
    }

    /// <summary>Abre o cadastro (sem pedido), a edição ou, com <paramref name="readOnly"/>, a visualização do pedido.</summary>
    private async Task OpenManageOrderAsync(Orders? order, bool readOnly = false)
    {
        var viewModel = GetService<ManageOrderViewModel>();
        if (order is not null)
            viewModel.PrepareEdit(order, readOnly);

        var view = new ManageOrdersView(viewModel)
        {
            Title = order is null ? "Adicionar Pedido - ranGO!"
                : readOnly ? "Detalhes do Pedido - ranGO!"
                : "Editar Pedido - ranGO!"
        };
        view.OrderSaved += async message =>
        {
            ShowAddPopup(order is null ? "Novo Pedido Adicionado!" : "Pedido Editado!", message);
            await ViewModel!.LoadAsync();
        };
        view.OrderDeleted += async message =>
        {
            ShowDeletePopup("Pedido Excluído!", message);
            await ViewModel!.LoadAsync();
        };
        await view.ShowDialog((Window)TopLevel.GetTopLevel(this)!);
    }

    private async void DeleteOrderButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (ViewModel is null) return;

        var confirm = await RangoWarn.CreateYesNo("Você tem certeza disso?",
            "Tem certeza que realmente quer excluir TODOS os pedidos concluídos do sistema?").ShowAsync();
        if (confirm == ButtonResult.No) return;

        var response = await ViewModel.DeleteClosedAsync();
        if (!response.isValid)
        {
            await RangoWarn.Create("Erro ao excluir pedidos", response.message, MessageBoxFlags.ERROR).ShowAsync();
            return;
        }
        ShowDeletePopup("Pedidos Fechados Excluídos!", response.message);
    }

    #endregion

    #region Cardápio

    /// <summary>O botão do topo abre o cardápio e, com ele aberto, passa a fechá-lo.</summary>
    private async void FoodMenuButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (_isMenuOpen)
        {
            CloseFoodMenu();
            return;
        }

        _isMenuOpen = true;
        ShowFoodButton.Content = "Fechar Cardápio";
        FoodMenuViewPanel.Classes.Add("OpenFoodMenuView");
        await FoodMenuView.LoadAsync();
    }

    private void CloseFoodMenu()
    {
        _isMenuOpen = false;
        ShowFoodButton.Content = "Ver Cardápio";
        FoodMenuViewPanel.Classes.Remove("OpenFoodMenuView");
    }

    #endregion

    private void ShowAddPopup(string title, string message)
    {
        AddPopup.IsOpen = true;
        AddProdLabel.Content = title;
        ContentAddTextBlock.Text = message;
    }

    private void ShowDeletePopup(string title, string message)
    {
        DeletePopup.IsOpen = true;
        DeleteProdLabel.Content = title;
        ContentDeleteTextBlock.Text = message;
    }

    private T GetService<T>() where T : notnull
        => ((ServiceProvider)this.FindResource(typeof(ServiceProvider))!).GetRequiredService<T>();
}
