using Rango.Business.Helpers;
using Rango.Business.DTOs;
using Rango.Business.DTOs.Users;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;
using Rango.Business.Settings;

namespace Rango.Business.Services;

public class UsersService : IUsersService
{
    private const string InvalidCredentials = "E-mail ou senha incorretos.";
    private readonly IUsersRepository _usersRepository;

    public UsersService(IUsersRepository usersRepository)
    {
        _usersRepository = usersRepository;
    }

    public async Task<ResponseData<Users>> Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            return ResponseData<Users>.Fail(InvalidCredentials);

        try
        {
            List<Users> candidates;
            using (await DbGate.EnterAsync())
                candidates = await _usersRepository.GetAllByEmailAsync(email.Trim());

            var user = candidates.FirstOrDefault(u =>
                !string.IsNullOrEmpty(u.PasswordHash) && BCrypt.Net.BCrypt.Verify(password, u.PasswordHash));

            return user is null
                ? ResponseData<Users>.Fail(InvalidCredentials)
                : ResponseData<Users>.Success("Login realizado com sucesso!", user);
        }
        catch (Exception ex)
        {
            return ResponseData<Users>.Fail(ServiceErrors.Friendly(ex, "Não foi possível realizar o login. Tente novamente."));
        }
    }

    public async Task<ResponseData<List<UserListDto>>> GetUsersByRestaurant(Guid restaurantId)
    {
        try
        {
            using var _ = await DbGate.EnterAsync();
            var users = await _usersRepository.GetAllByRestaurantAsync(restaurantId);
            var list = users
                .Select(u => new UserListDto(u.Id, u.FullName ?? u.Email ?? string.Empty, u.Role))
                .ToList();
            return ResponseData<List<UserListDto>>.Success("Usuários carregados.", list);
        }
        catch (Exception ex)
        {
            return ResponseData<List<UserListDto>>.Fail(ServiceErrors.Friendly(ex, "Não foi possível carregar os garçons."));
        }
    }
}
