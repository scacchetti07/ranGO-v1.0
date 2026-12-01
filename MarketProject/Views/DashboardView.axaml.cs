using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using Rango.App.Controls;
using Rango.App.ViewModels;

namespace Rango.App.Views;

public partial class DashboardView : UserControl
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(30);

    private readonly DispatcherTimer _pollTimer = new() { Interval = PollInterval };

    private DashboardViewModel? ViewModel => DataContext as DashboardViewModel;

    /// <summary>
    /// Alterações feitas neste computador chegam pelo aviso de alterações do ViewModel. Para refletir também
    /// o que outros computadores gravam no mesmo banco, o Dashboard é consultado de tempos em tempos,
    /// apenas enquanto está visível.
    /// </summary>
    public DashboardView()
    {
        InitializeComponent();
        AddHandler(FoodDashboardCards.ViewRequestedEvent, OnDishViewRequested);

        _pollTimer.Tick += async (_, _) =>
        {
            if (IsEffectivelyVisible)
                await RefreshAsync();
        };

        Loaded += async (_, _) =>
        {
            await RefreshAsync();
            _pollTimer.Start();
        };
        Unloaded += (_, _) => _pollTimer.Stop();
    }

    /// <summary>
    /// Resolve o ViewModel pelo tipo (o DataContext herdado do HomeView não é nulo) e recarrega os indicadores.
    /// Também é chamado pela tela principal sempre que a aba Dashboard é aberta.
    /// </summary>
    public async Task RefreshAsync()
    {
        if (ViewModel is null)
        {
            if (this.FindResource(typeof(ServiceProvider)) is not ServiceProvider provider)
                return;
            DataContext = provider.GetRequiredService<DashboardViewModel>();
        }
        await ViewModel!.LoadAsync();
    }

    /// <summary>Prato recente: abre o cadastro em modo visualização.</summary>
    private async void OnDishViewRequested(object? sender, DishRequestEventArgs e)
    {
        var view = new ManageFoodView(GetService<ManageFoodViewModel>(), e.Dish, readOnly: true)
        {
            Title = "Prato - ranGO!"
        };
        await view.ShowDialog((Window)TopLevel.GetTopLevel(this)!);
    }

    private T GetService<T>() where T : notnull
        => ((ServiceProvider)this.FindResource(typeof(ServiceProvider))!).GetRequiredService<T>();
}
