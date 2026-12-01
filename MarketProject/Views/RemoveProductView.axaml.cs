using System;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using MsBox.Avalonia.Enums;
using Rango.App.Extensions;
using Rango.App.Helpers;
using Rango.App.ViewModels;
using Rango.Business.Models;

namespace Rango.App.Views;

/// <summary>Quitar produto: dá baixa de uma quantidade no total em estoque.</summary>
public partial class RemoveProductView : Window
{
    public event Action<Products>? ProductWrittenOff;

    private RemoveProductViewModel ViewModel => (DataContext as RemoveProductViewModel)!;

    /// <summary>Necessário para o designer do Avalonia.</summary>
    public RemoveProductView()
    {
        InitializeComponent();
    }

    public RemoveProductView(RemoveProductViewModel viewModel) : this()
    {
        DataContext = viewModel;
        this.ResponsiveWindow();

        GtinIdTextBox.AddHandler(TextInputEvent, PreviewDigits, RoutingStrategies.Tunnel);
        RemoveTextBox.AddHandler(TextInputEvent, PreviewAmount, RoutingStrategies.Tunnel);

        viewModel.ProductWrittenOff += OnProductWrittenOff;
        viewModel.WriteOffFailed += OnWriteOffFailed;
        Closed += (_, _) =>
        {
            viewModel.ProductWrittenOff -= OnProductWrittenOff;
            viewModel.WriteOffFailed -= OnWriteOffFailed;
        };

        Opened += async (_, _) => await viewModel.LoadProductsAsync();
    }

    private void OnProductWrittenOff(Products product)
    {
        ProductWrittenOff?.Invoke(product);
        Close();
    }

    private async void OnWriteOffFailed(string message)
        => await RangoWarn.Create("Não foi possível quitar o produto", message, MessageBoxFlags.ERROR).ShowAsync();

    private void PreviewDigits(object? sender, TextInputEventArgs e)
        => e.Handled = !Regex.IsMatch(e.Text!, @"^[0-9]+$");

    /// <summary>Quantidade pode ser fracionada (ex.: 1,5 kg).</summary>
    private void PreviewAmount(object? sender, TextInputEventArgs e)
        => e.Handled = !Regex.IsMatch(e.Text!, @"^[0-9,]+$");

    private void ReturnStorage(object? sender, RoutedEventArgs e)
    {
        if (!ViewModel.HasUnsavedData)
        {
            Close();
            return;
        }

        Dispatcher.UIThread.Post(async () =>
        {
            var result = await RangoWarn.CreateYesNo("Dados ainda digitados.",
                "Ainda existem dados escritos nos campos \nRealmente deseja sair desta tela?").ShowAsync();
            if (result == ButtonResult.Yes) Close();
        }, DispatcherPriority.Background);
    }
}
