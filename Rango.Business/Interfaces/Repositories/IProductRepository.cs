using Rango.Business.Models;

namespace Rango.Business.Interfaces.Repositories;
public interface IProductRepository
{
    Task Add(Products product);
    Task Update(Products product);

    /// <summary>Exclusão lógica (is_deleted = true).</summary>
    Task SoftDelete(Products product);
    Task AddLimit(ProductLimits limits);
    Task UpdateLimits(ProductLimits limits);
    Task<Products?> GetByIdAsync(Guid productId);
    Task<Products?> GetByGtinAsync(string gtin, Guid restaurantId);
    Task<List<Products>> GetAllByRestaurantAsync(Guid restaurantId);
    Task<List<Products>> GetByIdsAsync(IEnumerable<Guid> productIds, Guid restaurantId);
    IEnumerable<Products> GetAllByPageAsync(int page = 1, int size = 10);
    IEnumerable<Products> FindAsync(Func<Products, bool> predicate);

}
