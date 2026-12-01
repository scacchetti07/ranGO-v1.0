using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rango.App.Services;
using Rango.App.ViewModels;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Interfaces.Services;
using Rango.Business.Interfaces.Settings;
using Rango.Business.Repository;
using Rango.Business.Services;
using Rango.Business.Services.Storage;
using Rango.Business.Settings;
using System;
using System.Net.Http;

namespace Rango.App.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCommonServices(this IServiceCollection collection, string connectionString, string viaCepUrl,
        IConfiguration? configuration = null)
    {
        InjectDefault(collection, connectionString, viaCepUrl);
        InjectPhotoStorage(collection, configuration);
        InjectRepositories(collection);
        InjectServices(collection);
        InjectScreens(collection);

        return collection;
    }
    public static void InjectDefault(IServiceCollection collection, string connectionString, string viaCepUrl)
    {
        collection.AddSingleton<RangoContext>();
        collection.AddDbContext<RangoContext>(op => op.UseNpgsql(connectionString));
        collection.AddSingleton<IUserSession, UserSession>();
        collection.AddSingleton<IDataChangeNotifier, DataChangeNotifier>();
        collection.AddHttpClient<IAddressesServices, AddressesService>(cl =>
        {
            cl.BaseAddress = new Uri(viaCepUrl.TrimEnd('/') + "/");
            cl.Timeout = TimeSpan.FromSeconds(10);
        });
    }

    /// <summary>
    /// Fotos no Supabase Storage quando "Supabase:Url", "Supabase:ServiceKey" e "Supabase:PhotosBucket"
    /// estão preenchidos; senão, em pasta local (%LOCALAPPDATA%\Rango\photos).
    /// </summary>
    public static void InjectPhotoStorage(IServiceCollection collection, IConfiguration? configuration)
    {
        var url = configuration?["Supabase:Url"];
        var key = configuration?["Supabase:ServiceKey"];
        var bucket = configuration?["Supabase:PhotosBucket"];

        if (!string.IsNullOrWhiteSpace(url) && !string.IsNullOrWhiteSpace(key) && !string.IsNullOrWhiteSpace(bucket))
            collection.AddSingleton<IPhotoStorage>(_ => new SupabasePhotoStorage(
                new HttpClient { Timeout = TimeSpan.FromSeconds(30) }, url, key, bucket));
        else
            collection.AddSingleton<IPhotoStorage>(_ => new LocalPhotoStorage());
    }

    public static void InjectRepositories(IServiceCollection collection)
    {
        collection.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<RangoContext>());
        collection.AddScoped<IDishesRepository, DishesRepository>();
        collection.AddScoped<IOrdersRepository, OrdersRepository>();
        collection.AddScoped<IProductRepository, ProductRepository>();
        collection.AddScoped<ISuppliersRepository, SuppliersRepository>();
        collection.AddScoped<IRestaurantRepository, RestaurantRepository>();
        collection.AddScoped<IUsersRepository, UsersRepository>();
        collection.AddScoped<IAddressesRepository, AddressesRepository>();
    }

    public static void InjectServices(IServiceCollection collection)
    {
        collection.AddScoped<IProductsService, ProductsService>();
        collection.AddScoped<ISupplierServices, SuppliersService>();
        collection.AddScoped<IUsersService, UsersService>();
        collection.AddScoped<IDishesService, DishesService>();
        collection.AddScoped<IOrdersService, OrdersService>();
    }

    public static void InjectScreens(IServiceCollection collection)
    {
        collection.AddTransient<LoginPageViewModel>();
        collection.AddTransient<HomeViewModel>();
        collection.AddTransient<ProductAddViewModel>();
        collection.AddTransient<StorageViewModel>();
        collection.AddTransient<SupplyViewModel>();
        collection.AddTransient<SupplyAddViewModel>();
        collection.AddTransient<RemoveProductViewModel>();
        collection.AddTransient<SendSupplyDeliverViewModel>();
        collection.AddTransient<DashboardViewModel>();
        collection.AddTransient<OrderHomeViewModel>();
        collection.AddTransient<ManageOrderViewModel>();
        collection.AddTransient<FoodMenuViewModel>();
        collection.AddTransient<ManageFoodViewModel>();
    }
}
