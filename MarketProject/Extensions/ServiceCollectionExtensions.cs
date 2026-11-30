using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Interfaces.Services;
using Rango.Business.Interfaces.Settings;
using Rango.Business.Repository;
using Rango.Business.Services;
using Rango.Business.Settings;

namespace Rango.App.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCommonServices(this IServiceCollection collection, string connectionString)
    {
        collection.AddDbContext<RangoContext>(op => op.UseNpgsql(connectionString));

        InjectRepositories(collection);
        InjectServices(collection);

        return collection;
    }
    public static void InjectDefault(IServiceCollection collection)
    {
        collection.AddSingleton<RangoContext>();
    }

    public static void InjectRepositories(IServiceCollection collection) 
    {
        collection.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<RangoContext>());
        collection.AddScoped<IDishesRepository, DishesRepository>();
        collection.AddScoped<IProductRepository, ProductRepository>();
    }

    public static void InjectServices(IServiceCollection collection)
    {
        collection.AddScoped<IProductsService, ProductsService>();
    }
}
