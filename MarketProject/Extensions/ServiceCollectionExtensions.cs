using Microsoft.Extensions.DependencyInjection;

namespace Rango.App.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddCommonServices(this IServiceCollection collection)
    {
        InjectRepositories(collection);
        InjectServices(collection);
    }

    public static void InjectRepositories(IServiceCollection collection) 
    {
        
    }

    public static void InjectServices(IServiceCollection collection)
    {

    }
}
