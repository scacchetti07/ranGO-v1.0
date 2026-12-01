using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rango.App.Extensions;
using Rango.App.Services;
using Rango.Business.Interfaces.Services;
using Rango.App.ViewModels;
using Rango.App.Views;
using Rango.Business.Settings;
using System;

namespace Rango.App;

public partial class App : Application
{

    private ServiceProvider _provider;
    public static IConfiguration Config { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        DisableAvaloniaDataAnnotationValidation();

        var collection = new ServiceCollection();
        var env = Environment.GetEnvironmentVariable("DOTNET_ENVIROMENT") ?? "Production";

        Config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
            .Build();


        string connectionString = Config.GetConnectionString("DefaultConnection");
        string viaCepUrl = Config.GetConnectionString("ViaCepHost");
        collection.AddCommonServices(connectionString, viaCepUrl, Config);

        _provider = collection.BuildServiceProvider();
        Resources[typeof(ServiceProvider)] = _provider;
        DishPhotoLoader.Initialize(_provider.GetRequiredService<IPhotoStorage>());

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

    /// <summary>
    /// O Avalonia valida sozinho os atributos [Required], [Range]... das propriedades no momento do binding,
    /// marcando os campos em vermelho antes de o usuário digitar. A validação fica só com o
    /// ObservableValidator (CommunityToolkit), que controla quando o erro aparece (ver ViewModelBase).
    /// </summary>
    private static void DisableAvaloniaDataAnnotationValidation()
    {
        var plugins = BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();
        foreach (var plugin in plugins)
            BindingPlugins.DataValidators.Remove(plugin);
    }
}
