using Rango.Business.Interfaces.Repositories;
using Rango.Business.Settings;

namespace Rango.Business.Repository;
public class DishesRepository : IDishesRepository
{
    private readonly RangoContext _context;

    public DishesRepository(RangoContext context)
    {
        _context = context;
    }
}
