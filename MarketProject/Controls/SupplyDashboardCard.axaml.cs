using System;
using System.Diagnostics;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Platform;
using Microsoft.Extensions.DependencyInjection;
using Rango.App.Helpers;
using Rango.App.ViewModels;
using Rango.App.Views;
using Rango.Business.Models;

namespace Rango.App.Controls;

/// <summary>Card do Dashboard com o fornecedor que está com entrega em andamento.</summary>
public partial class SupplyDashboardCard : UserControl
{
    public static readonly StyledProperty<Suppliers?> CurrentSupplyProperty =
        AvaloniaProperty.Register<SupplyDashboardCard, Suppliers?>(nameof(CurrentSupply));

    public Suppliers? CurrentSupply
    {
        get => GetValue(CurrentSupplyProperty);
        set => SetValue(CurrentSupplyProperty, value);
    }

    public SupplyDashboardCard()
    {
        InitializeComponent();
        CurrentSupplyProperty.Changed.AddClassHandler<SupplyDashboardCard>((card, _) => card.UpdateDashboardCard());
        UpdateDashboardCard();
    }

    private void UpdateDashboardCard()
    {
        var supply = CurrentSupply;
        var hasSupply = supply is not null;

        MoreInfoAboutSupplyButton.IsVisible = hasSupply;
        WhatsappButton.IsVisible = hasSupply && TextFormat.OnlyDigits(supply!.PhoneNumber).Length == 11;
        IsSupplyDefinied.IsVisible = !hasSupply;

        if (!hasSupply)
        {
            DashboardCardTitle.Text = "CHEGADA DO FORNECEDOR";
            DashboardCardMainContent.Text = "0 DIAS";
            return;
        }

        var name = new string((supply!.DisplayName ?? string.Empty).ToUpper().Take(10).ToArray());
        DashboardCardTitle.Text = $"CHEGADA DO {name}";
        DashboardCardMainContent.Text = $"{supply.Deadline} DIAS";
    }

    private void WhatsappButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (CurrentSupply is null) return;

        var phone = TextFormat.OnlyDigits(CurrentSupply.PhoneNumber);
        var message = Uri.EscapeDataString(
            $"Olá {CurrentSupply.DisplayName}, gostaria de saber como está o trajeto do meu pedido!");
        Process.Start(new ProcessStartInfo
        {
            FileName = $"https://api.whatsapp.com/send?phone=55{phone}&text={message}",
            UseShellExecute = true
        });
    }

    /// <summary>Abre o cadastro do fornecedor somente para visualização.</summary>
    private async void MoreInfoAboutSupplyButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (CurrentSupply is null) return;

        var viewModel = ((ServiceProvider)this.FindResource(typeof(ServiceProvider))!)
            .GetRequiredService<SupplyAddViewModel>();
        var view = new SupplyAddView(viewModel, CurrentSupply)
        {
            Title = "Fornecedor em entrega",
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ExtendClientAreaChromeHints = ExtendClientAreaChromeHints.NoChrome,
            ExtendClientAreaToDecorationsHint = true,
            CanResize = false,
            ShowInTaskbar = false,
            SizeToContent = SizeToContent.WidthAndHeight
        };
        view.SupplyAddTitle.Text = "MODO VISUALIZAÇÃO";
        view.SupplyAddTitle.Foreground = Brush.Parse("#D87249");
        foreach (var control in new Control[]
                 {
                     view.AddButton, view.ClearButton, view.NameTextBox, view.CepMaskedTextBox, view.DateLimitTextBox,
                     view.EmailTextBox, view.ProductsAutoCompleteBox, view.AddressTextBox, view.NumberTextBox,
                     view.PhoneMaskedTextBox, view.PhoneType, view.TagContentStackPanel
                 })
            control.IsEnabled = false;

        await view.ShowDialog((Window)TopLevel.GetTopLevel(this)!);
    }
}
