using Rango.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rango.Business.Interfaces.Repositories;

public interface IRestaurantRepository
{
    Task<Restaurants?> GetByName(string name);
    Task<Restaurants?> GetById(Guid id);
    Task<List<Restaurants>> GetAllPaginated(int page = 1, int size = 10);
}
