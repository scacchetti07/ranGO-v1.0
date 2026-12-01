using Rango.Business.Models;

namespace Rango.Business.Interfaces.Repositories;

public interface IUsersRepository
{
    /// <summary>O e-mail é único por restaurante, então pode haver mais de um usuário com o mesmo e-mail.</summary>
    Task<List<Users>> GetAllByEmailAsync(string email);

    Task<List<Users>> GetAllByRestaurantAsync(Guid restaurantId);

    Task<Users?> GetByIdAsync(Guid userId);
}
