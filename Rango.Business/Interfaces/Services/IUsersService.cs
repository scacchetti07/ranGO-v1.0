using Rango.Business.DTOs;
using Rango.Business.DTOs.Users;
using Rango.Business.Models;

namespace Rango.Business.Interfaces.Services;

public interface IUsersService
{
    Task<ResponseData<Users>> Login(string email, string password);

    /// <summary>Usuários do restaurante (garçons possíveis de um pedido).</summary>
    Task<ResponseData<List<UserListDto>>> GetUsersByRestaurant(Guid restaurantId);
}
