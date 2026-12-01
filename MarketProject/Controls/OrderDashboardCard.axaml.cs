using System;
using Avalonia;
using Avalonia.Controls;

namespace Rango.App.Controls;

/// <summary>Card do Dashboard com os pedidos em andamento (novos, em preparo e em atendimento).</summary>
public partial class OrderDashboardCard : UserControl
{
    public static readonly StyledProperty<int> OpenOrdersProperty =
        AvaloniaProperty.Register<OrderDashboardCard, int>(nameof(OpenOrders));

    public static readonly StyledProperty<double> OpenPercentageProperty =
        AvaloniaProperty.Register<OrderDashboardCard, double>(nameof(OpenPercentage));

    /// <summary>Pedidos ainda não fechados.</summary>
    public int OpenOrders
    {
        get => GetValue(OpenOrdersProperty);
        set => SetValue(OpenOrdersProperty, value);
    }

    /// <summary>Quanto os pedidos em andamento ocupam do total de pedidos (0 a 100).</summary>
    public double OpenPercentage
    {
        get => GetValue(OpenPercentageProperty);
        set => SetValue(OpenPercentageProperty, value);
    }

    public OrderDashboardCard()
    {
        InitializeComponent();
        OpenOrdersProperty.Changed.AddClassHandler<OrderDashboardCard>((card, _) => card.UpdateDashboardCard());
        OpenPercentageProperty.Changed.AddClassHandler<OrderDashboardCard>((card, _) => card.UpdateDashboardCard());
        UpdateDashboardCard();
    }

    private void UpdateDashboardCard()
    {
        DashboardCardMainContent.Text = OpenOrders == 1 ? "1 aberto" : $"{OpenOrders} abertos";

        var percentage = Math.Clamp(OpenPercentage, 0, 100);
        ProductsProgressBar.Maximum = 100;
        ProductsProgressBar.Value = percentage;
        ProgressBarPercentage.Content = $"{Math.Round(percentage, 0)}%";
    }
}
