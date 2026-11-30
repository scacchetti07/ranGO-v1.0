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
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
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
            .OrderBy(_ => _.Id)
            .Skip((page - 1) * size)
            .Take(size);
    }

    public async Task<Products?> GetByIdAsync(Guid productId)
    {
        return await _context.Products.Where(pr => pr.Id == productId && pr.IsDeleted == false).FirstOrDefaultAsync();
    }

    public async Task Update(Products product)
    {
        try
        {
            await _context.BeginTransactionAsync();
            _context.Products.Update(product);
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
                products.UpdatedAt = DateTime.UtcNow;
                await Update(products);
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
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
            throw;
        }
    }
}
