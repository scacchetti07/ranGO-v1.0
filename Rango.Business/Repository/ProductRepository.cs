using Microsoft.EntityFrameworkCore;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Models;
using Rango.Business.Settings;

namespace Rango.Business.Repository;

public class ProductRepository : IProductRepository
{
    private readonly RangoContext _context;

    public ProductRepository(RangoContext context)
    {
        _context = context;
    }

    public async Task Add(Products product)
    {
        try
        {
            await _context.BeginTransactionAsync();
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            await _context.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
            // Evita que o produto com erro continue rastreado e seja reenviado no próximo SaveChanges
            _context.ChangeTracker.Clear();
            throw;
        }
    }

    public IEnumerable<Products> FindAsync(Func<Products, bool> predicate)
    {
        return _context.Products
            .Include(_ => _.Limits)
            .Where(predicate);
    }

    public IEnumerable<Products> GetAllByPageAsync(int page = 1, int size = 10)
    {
        return _context.Products
            .Include(_ => _.Limits)
            .Include(_ => _.Restaurant)
            .OrderBy(_ => _.Id)
            .Skip((page - 1) * size)
            .Take(size);
    }

    public async Task<List<Products>> GetAllByRestaurantAsync(Guid restaurantId)
    {
        return await _context.Products
            .AsNoTracking()
            .Include(p => p.Limits)
            .Include(p => p.Suppliers!.Where(s => !s.IsDeleted))
            .Where(p => p.RestaurantId == restaurantId && !p.IsDeleted)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<List<Products>> GetByIdsAsync(IEnumerable<Guid> productIds, Guid restaurantId)
    {
        var ids = productIds.Distinct().ToList();
        return await _context.Products
            .Where(p => ids.Contains(p.Id) && p.RestaurantId == restaurantId && !p.IsDeleted)
            .ToListAsync();
    }

    public async Task<Products?> GetByIdAsync(Guid productId)
    {
        return await _context.Products
            .Include(_ => _.Limits)
            .Where(pr => pr.Id == productId && pr.IsDeleted == false).FirstOrDefaultAsync();
    }

    public async Task Update(Products product)
    {
        try
        {
            await _context.BeginTransactionAsync();
            if (_context.Entry(product).State == EntityState.Detached)
                _context.Products.Update(product);
            else
            {
                // Produto já rastreado: limites novos precisam ser marcados como inseridos explicitamente
                foreach (var limit in product.Limits ?? [])
                    if (_context.Entry(limit).State == EntityState.Detached)
                        _context.ProductLimits.Add(limit);
            }
            await _context.SaveChangesAsync();

            await _context.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task Remove(Products products, bool isHardDelete = false)
    {
        try
        {
            await _context.BeginTransactionAsync();

            if (!isHardDelete)
            {
                products.IsDeleted = true;
                products.UpdatedAt = DateTime.Now;
                _context.Products.Update(products);
            }
            else
                _context.Products.Remove(products);


            await _context.SaveChangesAsync();
            await _context.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task UpdateLimits(ProductLimits limits)
    {
        try
        {
            await _context.BeginTransactionAsync();

            _context.ProductLimits.Update(limits);

            await _context.SaveChangesAsync();
            await _context.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task AddLimit(ProductLimits limits)
    {
        try
        {
            await _context.BeginTransactionAsync();
            await _context.ProductLimits.AddAsync(limits);
            await _context.SaveChangesAsync();
            await _context.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<Products?> GetByGtinAsync(string gtin, Guid restaurantId)
    {
        return await _context.Products
            .Where(p => p.Gtin == gtin && p.RestaurantId == restaurantId && !p.IsDeleted)
            .Include(p => p.Limits)
            .FirstOrDefaultAsync();
    }
}
