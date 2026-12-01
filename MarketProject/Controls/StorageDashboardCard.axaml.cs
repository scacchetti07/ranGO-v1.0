using System;
using Avalonia;
using Avalonia.Controls;

namespace Rango.App.Controls;

/// <summary>Card do Dashboard com a contagem de produtos e a ocupação do estoque em relação aos limites máximos.</summary>
public partial class StorageDashboardCard : UserControl
{
    public static readonly StyledProperty<int> ProductCountProperty =
        AvaloniaProperty.Register<StorageDashboardCard, int>(nameof(ProductCount));

    public static readonly StyledProperty<double> StockPercentageProperty =
        AvaloniaProperty.Register<StorageDashboardCard, double>(nameof(StockPercentage));

    /// <summary>Quantidade de produtos ativos no estoque.</summary>
    public int ProductCount
    {
        get => GetValue(ProductCountProperty);
        set => SetValue(ProductCountProperty, value);
    }

    /// <summary>Ocupação do estoque (0 a 100) em relação à soma dos limites máximos.</summary>
    public double StockPercentage
    {
        get => GetValue(StockPercentageProperty);
        set => SetValue(StockPercentageProperty, value);
    }

    public StorageDashboardCard()
    {
        InitializeComponent();
        ProductCountProperty.Changed.AddClassHandler<StorageDashboardCard>((card, _) => card.UpdateDashboardCard());
        StockPercentageProperty.Changed.AddClassHandler<StorageDashboardCard>((card, _) => card.UpdateDashboardCard());
        UpdateDashboardCard();
    }

    private void UpdateDashboardCard()
    {
        DashboardCardMainContent.Text = ProductCount == 1 ? "1 item" : $"{ProductCount} itens";

        var percentage = Math.Clamp(StockPercentage, 0, 100);
        ProductsProgressBar.Maximum = 100;
        ProductsProgressBar.Value = percentage;
        ProgressBarPercentage.Content = $"{Math.Round(percentage, 0)}%";
    }
}
