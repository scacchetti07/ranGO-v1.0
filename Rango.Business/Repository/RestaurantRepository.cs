using Microsoft.EntityFrameworkCore;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Models;
using Rango.Business.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rango.Business.Repository;

public class RestaurantRepository : IRestaurantRepository
{
    private readonly RangoContext _context;

    public RestaurantRepository(RangoContext context)
    {
        _context = context;
    }

    public async Task<List<Restaurants>> GetAllPaginated(int page = 1, int size = 10)
    {
        return await _context.Restaurants
                .OrderBy(_ => _.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();
    }

    public async Task<Restaurants?> GetById(Guid id)
    {
        return await _context.Restaurants.Where(re => re.Id == id).FirstOrDefaultAsync();
    }

    public async Task<Restaurants?> GetByName(string name)
    {
        return await _context.Restaurants.Where(re => re.Name == name).FirstOrDefaultAsync();
    }
}
