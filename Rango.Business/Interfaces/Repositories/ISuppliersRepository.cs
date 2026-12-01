using Rango.Business.Models;

namespace Rango.Business.Interfaces.Repositories;
public interface ISuppliersRepository
{
    Task Add(Suppliers supplier);
    Task Update(Suppliers supplier);

    /// <summary>Exclusão lógica (is_deleted = true).</summary>
    Task SoftDelete(Suppliers supplier);
    Task<Suppliers?> GetByIdAsync(Guid supplierId);
    IEnumerable<Suppliers> GetAllByPageAsync(int page = 1, int size = 10);
    IEnumerable<Suppliers> FindAsync(Func<Suppliers, bool> predicate);
    Task<IEnumerable<Products>> GetProductsBySupplierId(Guid supplierId);

    /// <summary>
    /// Busca pelo CNPJ (só dígitos) dentro do restaurante, incluindo fornecedores excluídos,
    /// pois o CNPJ é único por restaurante (restaurant_id, cnpj).
    /// </summary>
    Task<Suppliers?> GetByCnpj(string cnpj, Guid restaurantId);
    Task<List<Suppliers>> GetAllByRestaurantAsync(Guid restaurantId);

    /// <summary>Fornecedor com entrega em andamento (status IN_TRANSIT) do restaurante.</summary>
    Task<Suppliers?> GetInDeliveryAsync(Guid restaurantId);
}
