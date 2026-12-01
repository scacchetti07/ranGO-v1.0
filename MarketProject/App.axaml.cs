using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rango.App.Extensions;
using Rango.App.Helpers;
using Rango.App.Services;
using Rango.Business.Interfaces.Services;
using Rango.App.ViewModels;
using Rango.App.Views;
using Rango.Business.Settings;
using System;

namespace Rango.App;

public partial class App : Application
{

    /// <summary>
    /// Conexão usada quando nenhuma foi configurada: o app abre normalmente, avisa o usuário e o login
    /// exibe a falha de conexão, em vez de o programa fechar na inicialização.
    /// </summary>
    private const string UnconfiguredConnection = "Host=localhost;Port=5432;Database=postgres;Timeout=5";

    private ServiceProvider _provider;
    public static IConfiguration Config { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>
    /// Monta a configuração (appsettings.json, depois appsettings.{DOTNET_ENVIRONMENT}.json e appsettings.Local.json,
    /// que guardam as credenciais fora do git), registra os serviços e abre o login. Um valor de conexão sem
    /// "chave=valor" (ex.: o placeholder "DATABASE_URL") é tratado como não configurado.
    /// </summary>
    public override void OnFrameworkInitializationCompleted()
    {
        DisableAvaloniaDataAnnotationValidation();

        var collection = new ServiceCollection();
        var env = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production";

        Config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true)
            .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
            .Build();

        string connectionString = Config.GetConnectionString("DefaultConnection");
        if (connectionString is not null && !connectionString.Contains('='))
            connectionString = null;
        string viaCepUrl = Config.GetConnectionString("ViaCepHost");
        collection.AddCommonServices(
            string.IsNullOrWhiteSpace(connectionString) ? UnconfiguredConnection : connectionString,
            viaCepUrl, Config);

        _provider = collection.BuildServiceProvider();
        Resources[typeof(ServiceProvider)] = _provider;
        DishPhotoLoader.Initialize(_provider.GetRequiredService<IPhotoStorage>());

        var vm = _provider.GetRequiredService<LoginPageViewModel>();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var loginPage = new LoginPage
            {
                DataContext = vm
            };
            if (string.IsNullOrWhiteSpace(connectionString))
                loginPage.Opened += async (_, _) => await RangoWarn.Create(
                    "Banco de dados não configurado",
                    "Informe a conexão com o banco (ConnectionStrings:DefaultConnection) no arquivo " +
                    "appsettings.Local.json, na pasta do programa. O passo a passo está no README do projeto.",
                    MessageBoxFlags.WARNING).ShowAsync();
            desktop.MainWindow = loginPage;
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
