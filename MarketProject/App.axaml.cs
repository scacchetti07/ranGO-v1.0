using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rango.App.Extensions;
using Rango.App.ViewModels;
using Rango.App.Views;
using Rango.Business.Settings;
using System;

namespace Rango.App;

public partial class App : Application
{

    private ServiceProvider _provider; // delcarando a váriavel de serviço
    public static IConfiguration Config { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        var env = Environment.GetEnvironmentVariable("DOTNET_ENVIROMENT") ?? "Production";

        Config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
            .Build();


        string connectionString = Config.GetConnectionString("DefaultConnection");
        collection.AddCommonServices(connectionString);

        collection.AddTransient<LoginPageViewModel>();
        collection.AddTransient<HomeViewModel>();

        _provider = collection.BuildServiceProvider();
        Resources[typeof(ServiceProvider)] = _provider;

        var vm = _provider.GetRequiredService<LoginPageViewModel>();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new LoginPage
            {
                DataContext = vm
            };
            desktop.Startup += (_, _) =>
            {
                _provider.GetRequiredService<RangoContext>();
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
