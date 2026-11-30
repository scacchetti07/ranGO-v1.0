using Microsoft.EntityFrameworkCore;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Models;
using Rango.Business.Settings;

namespace Rango.Business.Repository;
internal class SuppliersRepository : ISuppliersRepository
{
    private readonly RangoContext _context;

    public SuppliersRepository(RangoContext context)
    {
        _context = context;
    }

    public async Task Add(Suppliers supplier)
    {
        try
        {
            await _context.BeginTransactionAsync();
            await _context.Suppliers.AddAsync(supplier);
            await _context.SaveChangesAsync();
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
            throw;
        }
    }

    public IEnumerable<Suppliers> FindAsync(Func<Suppliers, bool> predicate)
    {
        return _context.Suppliers
            .Where(predicate);
    }

    public IEnumerable<Suppliers> GetAllByPageAsync(int page = 1, int size = 10)
    {
        return _context.Suppliers
            .OrderBy(_ => _.Id)
            .Skip((page - 1) * size)
            .Take(size);
    }

    public async Task<Suppliers?> GetByIdAsync(Guid supplierId)
    {
        return await _context.Suppliers.Where(pr => pr.Id == supplierId && pr.IsDeleted == false).FirstOrDefaultAsync();
    }

    public async Task Update(Suppliers supplier)
    {
        try
        {
            await _context.BeginTransactionAsync();
            _context.Suppliers.Update(supplier);
            await _context.SaveChangesAsync();

            await _context.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task Remove(Suppliers Suppliers, bool isHardDelete = false)
    {
        try
        {
            await _context.BeginTransactionAsync();

            if (!isHardDelete)
            {
                Suppliers.IsDeleted = true;
                await Update(Suppliers);
            }
            else
                _context.Suppliers.Remove(Suppliers);


            await _context.SaveChangesAsync();
            await _context.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<IEnumerable<Products>> GetProductsBySupplierId(Guid supplierId)
    {
        return (await GetByIdAsync(supplierId))?.Products ?? [];
    }

    public async Task<Suppliers?> GetByCnpj(string cnpj)
    {
        return await _context.Suppliers.Where(sp => sp.Cnpj == cnpj && sp.IsDeleted == false).FirstOrDefaultAsync();
    }
}
