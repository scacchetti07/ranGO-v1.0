using Microsoft.EntityFrameworkCore;
using Rango.Business.Enums;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Models;
using Rango.Business.Settings;

namespace Rango.Business.Repository;

public class OrdersRepository : IOrdersRepository
{
    private readonly RangoContext _context;

    public OrdersRepository(RangoContext context)
    {
        _context = context;
    }

    public async Task<List<Orders>> GetAllByRestaurantAsync(Guid restaurantId)
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.Dishes)
            .Include(o => o.Waiter)
            .Where(o => o.Waiter!.RestaurantId == restaurantId && !o.IsDeleted)
            .ToListAsync();
    }

    public async Task<Orders?> GetByIdAsync(Guid orderId)
    {
        return await _context.Orders
            .Include(o => o.Dishes)
            .Include(o => o.Waiter)
            .FirstOrDefaultAsync(o => o.Id == orderId && !o.IsDeleted);
    }

    public async Task<List<Orders>> GetByStatusAsync(Guid restaurantId, OrderStatusEnum status)
    {
        return await _context.Orders
            .Where(o => o.Waiter!.RestaurantId == restaurantId && o.Status == status && !o.IsDeleted)
            .ToListAsync();
    }

    public async Task Add(Orders order)
    {
        await RunInTransactionAsync(async () => await _context.Orders.AddAsync(order));
    }

    public async Task Update(Orders order)
    {
        await RunInTransactionAsync(() =>
        {
            if (_context.Entry(order).State == EntityState.Detached)
                _context.Orders.Update(order);
            return Task.CompletedTask;
        });
    }

    /// <summary>Exclusão lógica de um ou mais pedidos (is_deleted = true); os vínculos com os pratos são mantidos.</summary>
    public async Task SoftDelete(IEnumerable<Orders> orders)
    {
        await RunInTransactionAsync(() =>
        {
            foreach (var order in orders)
            {
                order.IsDeleted = true;
                if (_context.Entry(order).State == EntityState.Detached)
                    _context.Orders.Update(order);
            }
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
