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
        // TODO(remap): o provider era construído antes de registrar os serviços (GetRequiredService falhava)
        //var services = collection.BuildServiceProvider();
        //var vm = services.GetRequiredService<LoginPageViewModel>();

        var env = Environment.GetEnvironmentVariable("DOTNET_ENVIROMENT") ?? "Production";

        Config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
            .Build();

        // TODO(remap): a chave no appsettings.json é "DefaultConnection"
        //string connectionString = Config.GetConnectionString("Default");
        string connectionString = Config.GetConnectionString("DefaultConnection");
        collection.AddCommonServices(connectionString);

        // ViewModels resolvidos via DI (LoginPage usa HomeViewModel)
        collection.AddTransient<LoginPageViewModel>();
        collection.AddTransient<HomeViewModel>();

        _provider = collection.BuildServiceProvider();
        // LoginPage busca o provider via FindResource(typeof(ServiceProvider))
        Resources[typeof(ServiceProvider)] = _provider;

        var vm = _provider.GetRequiredService<LoginPageViewModel>();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new LoginPage
            {
                DataContext = vm
            };
            // TODO(remap): reativar quando o banco estiver configurado
            //desktop.Startup += (_, _) =>
            //{
            //    _provider.GetRequiredService<RangoContext>();
            //};
        }

        base.OnFrameworkInitializationCompleted();
    }
}
