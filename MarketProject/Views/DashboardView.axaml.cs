using System.Threading.Tasks;
using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;
using Rango.App.ViewModels;

namespace Rango.App.Views;

public partial class DashboardView : UserControl
{
    private DashboardViewModel? ViewModel => DataContext as DashboardViewModel;

    public DashboardView()
    {
        InitializeComponent();
        // TODO: Carregar os 3 últimos pratos do cardápio em FoodCardsStackPanel (FoodDashboardCards) e atualizar quando o cardápio mudar.

        // Recarrega sempre que a aba volta a ser exibida, refletindo a entrega definida em Fornecedores
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        // O DataContext herdado do HomeView não é nulo, por isso a checagem é pelo tipo do ViewModel
        if (ViewModel is null)
            DataContext = ((ServiceProvider)this.FindResource(typeof(ServiceProvider))!)
                .GetRequiredService<DashboardViewModel>();
        await ViewModel!.LoadAsync();
    }
}
