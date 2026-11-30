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
}
