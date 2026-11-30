using Microsoft.EntityFrameworkCore;
using Rango.Business.Enums;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Models;
using Rango.Business.Settings;

namespace Rango.Business.Repository;
public class SuppliersRepository : ISuppliersRepository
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
            await _context.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
            // Evita que o fornecedor com erro continue rastreado e seja reenviado no próximo SaveChanges
            _context.Entry(supplier).State = EntityState.Detached;
            throw;
        }
    }

    public IEnumerable<Suppliers> FindAsync(Func<Suppliers, bool> predicate)
    {
        return _context.Suppliers
            .Include(sp => sp.Addresses)
            .Where(predicate);
    }

    public IEnumerable<Suppliers> GetAllByPageAsync(int page = 1, int size = 10)
    {
        return _context.Suppliers
            .Include(sp => sp.Addresses)
            .OrderBy(_ => _.Id)
            .Skip((page - 1) * size)
            .Take(size);
    }

    public async Task<Suppliers?> GetByIdAsync(Guid supplierId)
    {
        return await _context.Suppliers
            .Include(sp => sp.Addresses)
            .Include(sp => sp.Products)
            .Where(pr => pr.Id == supplierId && pr.IsDeleted == false).FirstOrDefaultAsync();
    }

    public async Task Update(Suppliers supplier)
    {
        try
        {
            await _context.BeginTransactionAsync();
            // Se já está rastreado, o SaveChanges detecta as alterações (inclusive nas tabelas de ligação)
            if (_context.Entry(supplier).State == EntityState.Detached)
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

    public async Task Remove(Suppliers supplier, bool isHardDelete = false)
    {
        try
        {
            await _context.BeginTransactionAsync();

            if (!isHardDelete)
            {
                supplier.IsDeleted = true;
                supplier.Status = SupplierStatus.DELETED;
                if (_context.Entry(supplier).State == EntityState.Detached)
                    _context.Suppliers.Update(supplier);
            }
            else
                _context.Suppliers.Remove(supplier);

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

    public async Task<List<Suppliers>> GetAllByRestaurantAsync(Guid restaurantId)
    {
        return await _context.Suppliers
            .AsNoTracking()
            .Include(sp => sp.Addresses)
            .Include(sp => sp.Products!.Where(p => !p.IsDeleted))
            .Where(sp => sp.RestaurantId == restaurantId && sp.IsDeleted == false)
            .OrderBy(sp => sp.DisplayName)
            .ToListAsync();
    }

    public async Task<Suppliers?> GetInDeliveryAsync(Guid restaurantId)
    {
        return await _context.Suppliers
            .Include(sp => sp.Addresses)
            .Include(sp => sp.Products!.Where(p => !p.IsDeleted))
            .Where(sp => sp.RestaurantId == restaurantId && !sp.IsDeleted && sp.Status == SupplierStatus.IN_TRANSIT)
            .FirstOrDefaultAsync();
    }

    public async Task<Suppliers?> GetByCnpj(string cnpj, Guid restaurantId)
    {
        return await _context.Suppliers
            .Include(sp => sp.Addresses)
            .Include(sp => sp.Products)
            .Where(sp => sp.Cnpj == cnpj && sp.RestaurantId == restaurantId).FirstOrDefaultAsync();
    }
}
