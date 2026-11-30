using Rango.Business.DTOs;
using Rango.Business.Models;

namespace Rango.Business.Interfaces.Services;

public interface IUsersService
{
    Task<ResponseData<Users>> Login(string email, string password);
}
