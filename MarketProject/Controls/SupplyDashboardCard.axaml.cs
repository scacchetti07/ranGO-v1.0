using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Platform;
using Rango.App.Controllers;
using Rango.Business.Models;
using Rango.App.Views;
using MsBox.Avalonia;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;

namespace Rango.App.Controls;

public partial class SupplyDashboardCard : UserControl
{
    public static readonly StyledProperty<Suppliers> CurrentSupplyProperty =
        AvaloniaProperty.Register<SupplyDashboardCard, Suppliers>(nameof(CurrentSupply));
    public Suppliers CurrentSupply
    {
        get => GetValue(CurrentSupplyProperty);
        set => SetValue(CurrentSupplyProperty, value);
    }


    public SupplyDashboardCard()
    {
        InitializeComponent();
        //CurrentSupplyProperty.Changed.AddClassHandler<SupplyDashboardCard>((_, _) => UpdateDashboardCard());
        
        //if (CurrentSupply is not null) return;
        
        //MoreInfoAboutSupplyButton.IsVisible = false;
        //WhatsappButton.IsVisible = false;
        //IsSupplyDefinied.IsVisible = true;
    }

    private void UpdateDashboardCard()
    {
    //    if (CurrentSupply is null)
    //    {
    //        DashboardCardTitle.Text = $"CHEGADA DO FORNECEDOR";
    //        DashboardCardMainContent.Text = $"0 DIAS";
            
    //        MoreInfoAboutSupplyButton.IsVisible = false;
    //        WhatsappButton.IsVisible = false;
    //        IsSupplyDefinied.IsVisible = true;
    //        return;
    //    }
        
    //    var name = new string(CurrentSupply.Name.ToUpper().Take(10).ToArray());
    //    DashboardCardTitle.Text = $"CHEGADA DO {name}";
    //    DashboardCardMainContent.Text = $"{CurrentSupply.Deadline} DIAS";
        
    //    MoreInfoAboutSupplyButton.IsVisible = true;
    //    WhatsappButton.IsVisible = true;
    //    IsSupplyDefinied.IsVisible = false;
    }
    
    private void WhatsappButton_OnClick(object sender, RoutedEventArgs e)
    {
        //var phone = CurrentSupply.Phone.Replace("-", "").Replace("(", "").Replace(")", "").Replace("_", "").Trim();
        //ProcessStartInfo psi = new ProcessStartInfo
        //{
        //    FileName = $"https://api.whatsapp.com/send?phone=55{phone.Replace(" ", "")}&text=Olá {CurrentSupply.Name.ToLower()}, gostaria de saber como está o trajeto do meu pedido!",
        //    UseShellExecute = true
        //};
        //Process.Start(psi);
    }

    private async void MoreInfoAboutSupplyButton_OnClick(object sender, RoutedEventArgs e)
    {
        //SupplyAddView editSupply = new(CurrentSupply)
        //{
        //    Title = "Cadastro de Fornecedores",
        //    WindowStartupLocation= WindowStartupLocation.CenterScreen,
        //ExtendClientAreaChromeHints= ExtendClientAreaChromeHints.NoChrome,
        //    ExtendClientAreaToDecorationsHint = true,
        //    CanResize = false,
        //    ShowInTaskbar = false,
        //    SizeToContent = SizeToContent.WidthAndHeight
        //};
        //editSupply.SupplyAddTitle.Text = "MODO VISUALIZAÇÃO";
        //editSupply.SupplyAddTitle.Foreground = Brush.Parse("#D87249");
        
        //editSupply.AddButton.IsEnabled = false;
        //editSupply.ClearButton.IsEnabled = false;

        //editSupply.NameTextBox.IsEnabled = false;
        //editSupply.CepMaskedTextBox.IsEnabled = false;
        //editSupply.DateLimitTextBox.IsEnabled = false;
        //editSupply.EmailTextBox.IsEnabled = false;
        //editSupply.ProductsAutoCompleteBox.IsEnabled = false;
        //editSupply.AddressTextBox.IsEnabled = false;
        //editSupply.TagContentStackPanel.IsEnabled = false;
        //await editSupply.ShowDialog((Window)Parent!.Parent!.Parent!.Parent!.Parent!.Parent!.Parent!.Parent!);
    }
}