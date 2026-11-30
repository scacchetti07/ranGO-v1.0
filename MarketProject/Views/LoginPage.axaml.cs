using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Rango.App.ViewModels;
using Microsoft.Extensions.DependencyInjection; // biblioteca da injeção de dependência
using Rango.App.Extensions;
using MsBox.Avalonia;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;

namespace Rango.App.Views;

public partial class LoginPage : Window
{
    private LoginPageViewModel ViewModel => DataContext as LoginPageViewModel;
    public LoginPage()
    {
        InitializeComponent();
        this.ResponsiveWindow();
    }

    private async void btnlogin(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button) button.IsEnabled = false;
        var error = await ViewModel.LoginAsync(txtUser.Text ?? string.Empty, txtPass.Text ?? string.Empty);
        if (sender is Button btn) btn.IsEnabled = true;

        if (error is null)
        {
            var homeView = new HomeView()
            {
                DataContext = ((ServiceProvider)this.FindResource(typeof(ServiceProvider))!)
                    .GetRequiredService<HomeViewModel>()
            };
            homeView.Show();
            Close(); return;
        }
        
        var msgbox = MessageBoxManager.GetMessageBoxStandard(new MessageBoxStandardParams {
            ContentHeader = "Credenciais Incorretas!!",
            ContentMessage = error,
            ButtonDefinitions = ButtonEnum.Ok,
            Icon = MsBox.Avalonia.Enums.Icon.Error,
            CanResize = false,
            ShowInCenter = true,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            SystemDecorations = SystemDecorations.BorderOnly
        });
        txtPass.Text = string.Empty;
        await msgbox.ShowAsync();
    }
}