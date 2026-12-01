using Microsoft.EntityFrameworkCore;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Models;
using Rango.Business.Settings;

namespace Rango.Business.Repository;

public class DishesRepository : IDishesRepository
{
    private readonly RangoContext _context;

    public DishesRepository(RangoContext context)
    {
        _context = context;
    }

    public async Task<List<Categories>> GetCategoriesAsync()
    {
        return await _context.Categories.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task AddCategoriesAsync(IEnumerable<Categories> categories)
    {
        await RunInTransactionAsync(async () => await _context.Categories.AddRangeAsync(categories));
    }

    public async Task<Menus?> GetMenuByRestaurantAsync(Guid restaurantId)
    {
        return await _context.Menus.FirstOrDefaultAsync(m => m.RestaurantId == restaurantId);
    }

    public async Task AddMenuAsync(Menus menu)
    {
        await RunInTransactionAsync(async () => await _context.Menus.AddAsync(menu));
    }

    public async Task<List<Dishes>> GetAllByRestaurantAsync(Guid restaurantId)
    {
        return await _context.Dishes
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.Ingredients!).ThenInclude(i => i.Product)
            .Where(d => d.Menu!.RestaurantId == restaurantId && !d.IsDeleted)
            .OrderBy(d => d.Name)
            .ToListAsync();
    }

    public async Task<Dishes?> GetByIdAsync(Guid dishId)
    {
        return await _context.Dishes
            .Include(d => d.Menu)
            .Include(d => d.Ingredients)
            .Include(d => d.Orders!.Where(o => !o.IsDeleted)).ThenInclude(o => o.Dishes)
            .FirstOrDefaultAsync(d => d.Id == dishId && !d.IsDeleted);
    }

    public async Task<List<Dishes>> GetByIdsAsync(IEnumerable<Guid> dishIds, Guid restaurantId, bool includeDeleted = false)
    {
        var ids = dishIds.Distinct().ToList();
        return await _context.Dishes
            .Where(d => ids.Contains(d.Id) && d.Menu!.RestaurantId == restaurantId && (includeDeleted || !d.IsDeleted))
            .ToListAsync();
    }

    public async Task<bool> ExistsWithNameAsync(string name, Guid menuId, Guid? ignoreDishId = null)
    {
        var normalized = name.Trim().ToLower();
        return await _context.Dishes.AnyAsync(d =>
            d.MenuId == menuId && !d.IsDeleted && d.Name!.ToLower() == normalized &&
            (ignoreDishId == null || d.Id != ignoreDishId));
    }

    public async Task Add(Dishes dish)
    {
        await RunInTransactionAsync(async () => await _context.Dishes.AddAsync(dish));
    }

    /// <summary>
    /// Salva o prato. Quando ele já está rastreado, os ingredientes novos são marcados como inseridos
    /// explicitamente, pois o Id deles é gerado no código.
    /// </summary>
    public async Task Update(Dishes dish)
    {
        await RunInTransactionAsync(() =>
        {
            if (_context.Entry(dish).State == EntityState.Detached)
                _context.Dishes.Update(dish);
            else
            {
                foreach (var ingredient in dish.Ingredients ?? [])
                    if (_context.Entry(ingredient).State == EntityState.Detached)
                        _context.DishProducts.Add(ingredient);
            }
            return Task.CompletedTask;
        });
    }

    /// <summary>Exclusão lógica: marca is_deleted, mantendo o prato no histórico dos pedidos.</summary>
    public async Task SoftDelete(Dishes dish)
    {
        await RunInTransactionAsync(() =>
        {
            dish.IsDeleted = true;
            dish.UpdatedAt = DateTime.Now;
            if (_context.Entry(dish).State == EntityState.Detached)
                _context.Dishes.Update(dish);
            return Task.CompletedTask;
        });
    }

    /// <summary>
    /// Executa a alteração em transação. Em caso de erro, descarta as alterações pendentes
    /// para que não sejam reenviadas no próximo SaveChanges.
    /// </summary>
    private async Task RunInTransactionAsync(Func<Task> action)
    {
        try
        {
            await _context.BeginTransactionAsync();
            await action();
            await _context.SaveChangesAsync();
            await _context.CommitTransactionAsync();
        }
        catch (Exception)
        {
            await _context.RollbackTransactionAsync();
            _context.ChangeTracker.Clear();
            throw;
        }
    }
}
