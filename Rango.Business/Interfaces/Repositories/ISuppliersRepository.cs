using Rango.Business.Models;

namespace Rango.Business.Interfaces.Repositories;
internal interface ISuppliersRepository
{
    Task Add(Suppliers supplier);
    Task Update(Suppliers supplier);
    Task Remove(Suppliers supplier, bool isHardDelete = false);
    Task<Suppliers?> GetByIdAsync(Guid supplierId);
    IEnumerable<Suppliers> GetAllByPageAsync(int page = 1, int size = 10);
    IEnumerable<Suppliers> FindAsync(Func<Suppliers, bool> predicate);
    Task<IEnumerable<Products>> GetProductsBySupplierId(Guid supplierId);
    Task<Suppliers?> GetByCnpj(string cnpj);

}
