using Microsoft.EntityFrameworkCore;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Models;
using Rango.Business.Settings;

namespace Rango.Business.Repository;

public class AddressesRepository : IAddressesRepository
{
    private readonly RangoContext _context;

    public AddressesRepository(RangoContext context)
    {
        _context = context;
    }

    public async Task Add(Addresses address)
    {
        try
        {
            await _context.BeginTransactionAsync();
            await _context.Addresses.AddAsync(address);
            await _context.SaveChangesAsync();
            await _context.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
            _context.Entry(address).State = EntityState.Detached;
            throw;
        }
    }

    public IEnumerable<Addresses> FindAsync(Func<Addresses, bool> predicate)
    {
        return _context.Addresses.Where(predicate);
    }

    public async Task<Addresses?> GetByCep(string cep)
    {
        return await _context.Addresses.Where(a => a.Cep == cep).FirstOrDefaultAsync();
    }

    public async Task<Addresses?> GetByIdAsync(Guid addressId)
    {
        return await _context.Addresses.Where(a => a.Id == addressId).FirstOrDefaultAsync();
    }

    /// <summary>A tabela addresses não tem exclusão lógica, então a remoção é sempre definitiva.</summary>
    public async Task Remove(Addresses address, bool isHardDelete = false)
    {
        try
        {
            await _context.BeginTransactionAsync();
            _context.Addresses.Remove(address);
            await _context.SaveChangesAsync();
            await _context.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task Update(Addresses address)
    {
        try
        {
            await _context.BeginTransactionAsync();
            if (_context.Entry(address).State == EntityState.Detached)
                _context.Addresses.Update(address);
            await _context.SaveChangesAsync();
            await _context.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
            throw;
        }
    }
}
