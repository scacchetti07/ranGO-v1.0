using Rango.Business.Models;

namespace Rango.Business.Interfaces.Repositories;
public interface IAddressesRepository
{
    Task Add(Addresses address);
    Task Update(Addresses address);
    Task Remove(Addresses address, bool isHardDelete = false);
    Task<Addresses?> GetByIdAsync(Guid addressId);
    IEnumerable<Addresses> FindAsync(Func<Addresses, bool> predicate);
    Task<Addresses?> GetByCep(string cep);
}
