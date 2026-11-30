using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Timers;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Rango.App.Controls;
using Rango.Business.Models;
using Rango.App.ViewModels;
using MsBox.Avalonia;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;
using CommunityToolkit.Mvvm.Input;
using Rango.Business.Enums;

namespace Rango.App.Views;

public partial class OrderHomeView : UserControl
{
    private Button? _selectedButton;
    private ICommand _returnCommand;
    private OrderHomeViewModel _vm => DataContext as OrderHomeViewModel;

    public delegate void OrderSelectedChanged(OrderStatusEnum? order);

    public event OrderSelectedChanged? OrderSelected;

    public OrderHomeView()
    {
        InitializeComponent();
        toggleSelectedButton(AllOrdersButton);
        UpdateOrders();

        OrderSelected += (order) =>
        {
            if (order is null)
                UpdateOrders();
            else
                UpdateOrders(order);

            if (order == OrderStatusEnum.CLOSED)
            {
                DeleteOrderButton.IsVisible = true;
                OrderHomeButtons.Margin = new Thickness(243, 0);
            }
            else
            {
                DeleteOrderButton.IsVisible = false;
                OrderHomeButtons.Margin = new Thickness(314, 0);
            }
        };

        // TODO: Recarregar os pedidos quando forem alterados e, em caso de edição, exibir o AddPopup "Pedido Editado!".
    }

    private void unSelectButton()
    {
        _selectedButton?.Classes.Remove("IsSelected");
        OrderCardsPanel.Classes.Remove("AnimationOrderTransition");
    }

    private void selectButton(Button? btn)
    {
        _selectedButton = btn;
        _selectedButton!.Classes.Add("IsSelected");
        OrderCardsPanel.Classes.Add("AnimationOrderTransition");
    }

    private void toggleSelectedButton(Button? btn)
    {
        unSelectButton();
        selectButton(btn);
    }

    private void UpdateOrders()
    {
        OrderCardsPanel.Children.Clear();
        // TODO: Buscar todos os pedidos (via service de Orders) e adicionar um OrderCards por pedido em OrderCardsPanel.
    }

    private void UpdateOrders(OrderStatusEnum? orderStatus)
    {
        if (orderStatus is null) return;

        OrderCardsPanel.Children.Clear();
        // TODO: Buscar os pedidos filtrados por orderStatus e adicionar um OrderCards por pedido em OrderCardsPanel.
    }

    private void UpdateOrders(IEnumerable<Orders> searchedList)
    {
        OrderCardsPanel.Children.Clear();
        // TODO: Adicionar um OrderCards por pedido de searchedList em OrderCardsPanel.
    }

    private void AllOrders_OnClick(object sender, RoutedEventArgs e)
    {
        toggleSelectedButton(sender as Button);
        OrderSelected?.Invoke(null);
    }

    private void NewOrders_OnClick(object sender, RoutedEventArgs e)
    {
        toggleSelectedButton(sender as Button);
        OrderSelected?.Invoke(OrderStatusEnum.NEW);
    }

    private void PreparingOrders_OnClick(object sender, RoutedEventArgs e)
    {
        toggleSelectedButton(sender as Button);
        OrderSelected?.Invoke(OrderStatusEnum.PREPARING);
    }

    private void ClosedOrders_OnClick(object sender, RoutedEventArgs e)
    {
        toggleSelectedButton(sender as Button);
        OrderSelected?.Invoke(OrderStatusEnum.CLOSED);
    }

    private async void AddOrder_OnClick(object sender, RoutedEventArgs e)
    {
        ManageOrdersView manageOrdersView = new() { Title = "Adicionar Pedido - ranGO!" };
        await manageOrdersView.ShowDialog((Window)Parent!.Parent!.Parent!.Parent!);

        try
        {
            // TODO: Obter o pedido (manageOrdersView.GetOrder()), validar que possui pratos, persistir (via service de Orders)
            //       e exibir o AddPopup "Novo Pedido Adicionado!" com os 4 últimos dígitos do Id.
            if (_selectedButton.Name == "AllOrdersButton")
                OrderSelected?.Invoke(null);
        }
        catch (Exception ex)
        {
            var msgBox = MessageBoxManager.GetMessageBoxStandard(new MessageBoxStandardParams
            {
                ContentHeader = "Erro ao cadastrar um novo pedido",
                ContentMessage = ex.Message,
                ButtonDefinitions = ButtonEnum.Ok,
                Icon = Icon.Error,
                CanResize = false,
                ShowInCenter = true,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                SystemDecorations = SystemDecorations.BorderOnly
            });
            await msgBox.ShowAsync().ConfigureAwait(false);
        }
    }

    private void SearchTextBox_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        var keyword = SearchTextBox.Text;
        if (keyword.Length < 1)
        {
            UpdateOrders();
            return;
        }

        // TODO: Se keyword for numérico, filtrar pedidos pelo número da mesa; caso contrário, pelo final do Id.
        IEnumerable<Orders> searchedList = new List<Orders>();

        UpdateOrders(searchedList);
    }

    private void FoodMenuButton_OnClick(object sender, RoutedEventArgs e)
    {
        FoodMenuViewPanel.Classes.Add("OpenFoodMenuView");
        
        FoodMenuView.ExitButton.Command = new RelayCommand(() =>
        {
            FoodMenuViewPanel.Classes.Remove("OpenFoodMenuView");
        });
    }

    private async void DeleteOrderButton_OnClick(object sender, RoutedEventArgs e)
    {
        var msgBox = MessageBoxManager.GetMessageBoxStandard(new MessageBoxStandardParams
        {
            ContentHeader = "Você tem certeza disso?",
            ContentMessage = "Tem certeza que realmente quer excluir TODOS os pedidos concluídos do sistema?",
            ButtonDefinitions = ButtonEnum.YesNo,
            Icon = Icon.Warning,
            CanResize = false,
            ShowInCenter = true,
            SizeToContent = SizeToContent.WidthAndHeight,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
          SystemDecorations = SystemDecorations.BorderOnly
        });
        var result = await msgBox.ShowAsync().ConfigureAwait(false);
        if (result == ButtonResult.No) return;

        // TODO: Excluir todos os pedidos com status CLOSED (via service de Orders) e recarregar a lista.
    }
}