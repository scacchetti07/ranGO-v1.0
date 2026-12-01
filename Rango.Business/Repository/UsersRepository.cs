using Microsoft.EntityFrameworkCore;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Models;
using Rango.Business.Settings;

namespace Rango.Business.Repository;

public class UsersRepository : IUsersRepository
{
    private readonly RangoContext _context;

    public UsersRepository(RangoContext context)
    {
        _context = context;
    }

    public async Task<List<Users>> GetAllByEmailAsync(string email)
    {
        return await _context.Users
            .AsNoTracking()
            .Include(u => u.Restaurant)
            .Where(u => u.Email == email)
            .ToListAsync();
    }

    public async Task<List<Users>> GetAllByRestaurantAsync(Guid restaurantId)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(u => u.RestaurantId == restaurantId)
            .OrderBy(u => u.FullName)
            .ToListAsync();
    }

    public async Task<Users?> GetByIdAsync(Guid userId)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId);
    }
}
