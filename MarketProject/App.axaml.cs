using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Rango.App.Extensions;
using Rango.App.ViewModels;
using Rango.App.Views;
using Rango.Business.Models;

namespace Rango.App;

public partial class App : Application
{

    private ServiceProvider _provider; // delcarando a váriavel de serviço
    
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        collection.AddCommonServices();

        var services = collection.BuildServiceProvider();
        var vm = services.GetRequiredService<LoginPageViewModel>();
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new LoginPage
            {
                DataContext = vm
            };
            desktop.Startup += (_, _) =>
            {
                _provider.GetRequiredService<RangoDBContext>();
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}