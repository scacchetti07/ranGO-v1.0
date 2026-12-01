using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using Rango.App.Helpers;
using Rango.App.ViewModels;

namespace Rango.App.Controls;

/// <summary>Card do pedido. Editar e avançar status sobem como eventos roteados para a tela tratar.</summary>
public partial class OrderCards : UserControl
{
    public static readonly StyledProperty<OrderCardItem?> OrderProperty =
        AvaloniaProperty.Register<OrderCards, OrderCardItem?>(nameof(Order));

    public static readonly RoutedEvent<OrderRequestEventArgs> EditRequestedEvent =
        RoutedEvent.Register<OrderCards, OrderRequestEventArgs>(nameof(EditRequested), RoutingStrategies.Bubble);

    public static readonly RoutedEvent<OrderRequestEventArgs> ViewRequestedEvent =
        RoutedEvent.Register<OrderCards, OrderRequestEventArgs>(nameof(ViewRequested), RoutingStrategies.Bubble);

    public static readonly RoutedEvent<OrderRequestEventArgs> AdvanceStatusRequestedEvent =
        RoutedEvent.Register<OrderCards, OrderRequestEventArgs>(nameof(AdvanceStatusRequested), RoutingStrategies.Bubble);

    public OrderCardItem? Order
    {
        get => GetValue(OrderProperty);
        set => SetValue(OrderProperty, value);
    }

    public event EventHandler<OrderRequestEventArgs> EditRequested
    {
        add => AddHandler(EditRequestedEvent, value);
        remove => RemoveHandler(EditRequestedEvent, value);
    }

    public event EventHandler<OrderRequestEventArgs> ViewRequested
    {
        add => AddHandler(ViewRequestedEvent, value);
        remove => RemoveHandler(ViewRequestedEvent, value);
    }

    public event EventHandler<OrderRequestEventArgs> AdvanceStatusRequested
    {
        add => AddHandler(AdvanceStatusRequestedEvent, value);
        remove => RemoveHandler(AdvanceStatusRequestedEvent, value);
    }

    public OrderCards()
    {
        InitializeComponent();
        OrderProperty.Changed.AddClassHandler<OrderCards>((card, _) => card.UpdateOrderCard());
        ActualThemeVariantChanged += (_, _) => UpdateBackgroundColorTheme();
        UpdateBackgroundColorTheme();
    }

    /// <summary>
    /// Preenche o card. O ItemsControl reaproveita o card ao atualizar a lista, então o botão de status
    /// volta habilitado aqui. Pedido fechado não tem próxima etapa nem edição: mostra só "Ver detalhes".
    /// </summary>
    private void UpdateOrderCard()
    {
        if (Order is not { } order) return;

        TableNumberLabel.Content = order.TableLabel;
        OrderIdLabel.Content = order.Code;
        WaiterNameLabel.Content = order.WaiterName;
        OrderFoodsLabel.Text = order.DishesSummary;
        ToolTip.SetTip(OrderFoodsLabel, order.DishesSummary);
        OrderTotalTextBlock.Text = order.TotalText;

        OrderStatusStackPanel.Children.Clear();
        OrderStatusStackPanel.Children.Add(GenerateOrderTag(order));

        var next = OrderStatusStyle.NextAction(order.Status);
        OrderStatusButton.IsEnabled = true;
        OrderStatusButton.IsVisible = next is not null;
        EditOrderButton.IsVisible = next is not null;
        ViewOrderButton.IsVisible = next is null;
        if (next is { } action)
        {
            OrderStatusButton.Background = action.background;
            ButtonIconSvg.Path = action.icon;
            ToolTip.SetTip(OrderStatusButton, action.tooltip);
        }
    }

    private void UpdateBackgroundColorTheme()
    {
        OrderCard.Background = ActualThemeVariant == ThemeVariant.Dark
            ? Brush.Parse("#E8EEF7")
            : Brush.Parse("#BCC4D0");
    }

    private static Border GenerateOrderTag(OrderCardItem order)
    {
        var (background, border, foreground) = OrderStatusStyle.TagColors(order.Status);
        return new Border
        {
            Child = new TextBlock { Text = OrderStatusStyle.Label(order.Status), Foreground = foreground },
            Background = background,
            BorderBrush = border,
            Classes = { "OrderStatusTag" }
        };
    }

    private void EditOrder_OnClick(object? sender, RoutedEventArgs e)
    {
        if (Order is not null)
            RaiseEvent(new OrderRequestEventArgs(EditRequestedEvent, Order));
    }

    private void ViewOrder_OnClick(object? sender, RoutedEventArgs e)
    {
        if (Order is not null)
            RaiseEvent(new OrderRequestEventArgs(ViewRequestedEvent, Order));
    }

    /// <summary>Desabilita o botão até o status ser salvo, evitando clique duplo; o card é atualizado em seguida.</summary>
    private void OrderStatus_OnClick(object? sender, RoutedEventArgs e)
    {
        if (Order is null) return;
        OrderStatusButton.IsEnabled = false;
        RaiseEvent(new OrderRequestEventArgs(AdvanceStatusRequestedEvent, Order));
    }

    /// <summary>Reabilita o botão de status (quando a atualização falhou).</summary>
    public void ResetStatusButton() => OrderStatusButton.IsEnabled = true;
}

public class OrderRequestEventArgs : RoutedEventArgs
{
    public OrderCardItem Order { get; }

    public OrderRequestEventArgs(RoutedEvent routedEvent, OrderCardItem order) : base(routedEvent)
    {
        Order = order;
    }
}
