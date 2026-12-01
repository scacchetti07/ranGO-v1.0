using System.Threading.Tasks;
using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;
using Rango.App.Controls;
using Rango.App.ViewModels;

namespace Rango.App.Views;

public partial class DashboardView : UserControl
{
    private DashboardViewModel? ViewModel => DataContext as DashboardViewModel;

    public DashboardView()
    {
        InitializeComponent();
        AddHandler(FoodDashboardCards.ViewRequestedEvent, OnDishViewRequested);

        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        if (ViewModel is null)
            DataContext = GetService<DashboardViewModel>();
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
