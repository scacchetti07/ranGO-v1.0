using System;
using System.Collections.Generic;
using Avalonia;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Rango.App.Extensions;
using Rango.Business.Models;
using Rango.App.ViewModels;
using MsBox.Avalonia;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;

namespace Rango.App.Views;

public partial class HomeView : Window
{
    private Button? _selectedButton;

    /// <summary>ViewModel da tela principal (navegação entre as abas).</summary>
    private HomeViewModel ViewModel => DataContext as HomeViewModel;
    
    public HomeView()
    {
        InitializeComponent();
        Application.Current.ActualThemeVariantChanged += (_, _) =>
        {
            var theme = Application.Current.RequestedThemeVariant.ToString();
            switch (theme)
            {
                case "Light":
                    Classes.Add("Light");
                    break;
                case "Dark":
                    Classes.Remove("Light");
                    break;
            }
        };
        this.ResponsiveWindow();
    }

    /// <summary>Remove o estilo de selecionado do botão atual, se houver.</summary>
    private void unSelectButton()
    {
        _selectedButton?.Classes.Remove("isSelected");
    }

    /// <summary>Adiciona a seleção visual no botão clicado.</summary>
    private void selectButton(Button? btn)
    {
        _selectedButton = btn;
        _selectedButton.Classes.Add("isSelected");
    }

    /// <summary>Move a seleção visual do botão anterior para o botão clicado.</summary>
    private void toggleSelectedButton(Button? btn)
    {
        unSelectButton();
        selectButton(btn);
    }
    
    private void btnDashboard(object sender, RoutedEventArgs e)
    {
        OpenDashboard(sender as Button);
    }

    /// <summary>Abre a aba Dashboard já com os indicadores atualizados.</summary>
    private async void OpenDashboard(Button? button)
    {
        TabGeral.SelectedIndex = 1;
        toggleSelectedButton(button);
        await DashboardScreen.RefreshAsync();
    }
    private void btnStorage(object sender, RoutedEventArgs e)
    {
        TabGeral.SelectedIndex = 2;
        toggleSelectedButton(sender as Button);
    }
    private void BtnSupply(object sender, RoutedEventArgs e)
    {
        TabGeral.SelectedIndex = 3;
        toggleSelectedButton(sender as Button);
    }

    private void btnOrder(object sender, RoutedEventArgs e)
    {
        TabGeral.SelectedIndex = 4;
        toggleSelectedButton(sender as Button);
    }

    private void btnSettings(object sender, RoutedEventArgs e)
    {
        TabGeral.SelectedIndex = 5;
        toggleSelectedButton(sender as Button);
    }

    private async void btnExit(object sender, RoutedEventArgs e)
    {
        var msgBox = MessageBoxManager.GetMessageBoxStandard(new MessageBoxStandardParams
        {
            ContentHeader = "Encerrar sessão e Sair do Sistema?",
            ContentMessage = "Você tem certeza que realmente quer encerrar a sessão?",
            ButtonDefinitions = ButtonEnum.YesNo, 
            Icon = MsBox.Avalonia.Enums.Icon.Warning,
            CanResize = false,
            ShowInCenter = true,
            SizeToContent = SizeToContent.WidthAndHeight,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            SystemDecorations = SystemDecorations.BorderOnly
        });
        var result = await msgBox.ShowWindowDialogAsync(this);
        if (result == ButtonResult.No) return;
        Environment.Exit(0);
    }

    private void OpenDashboardToBegin_OnClick(object sender, RoutedEventArgs e)
    {
        OpenDashboard(DashboardButton);
    }
}