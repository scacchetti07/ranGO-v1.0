using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rango.App.Services;
using Rango.App.ViewModels;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Interfaces.Services;
using Rango.Business.Interfaces.Settings;
using Rango.Business.Repository;
using Rango.Business.Services;
using Rango.Business.Settings;
using System;

namespace Rango.App.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCommonServices(this IServiceCollection collection, string connectionString, string viaCepUrl)
    {
        InjectDefault(collection, connectionString, viaCepUrl);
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
        collection.AddHttpClient<IAddressesServices, AddressesService>(cl =>
        {
            // A barra final é necessária para que a rota relativa "{cep}/json/" mantenha o "/ws" da URL base
            cl.BaseAddress = new Uri(viaCepUrl.TrimEnd('/') + "/");
            cl.Timeout = TimeSpan.FromSeconds(10);
        });
    }

    public static void InjectRepositories(IServiceCollection collection) 
    {
        collection.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<RangoContext>());
        collection.AddScoped<IDishesRepository, DishesRepository>();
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
    }
}
