using Rango.Business.Helpers;
using Rango.Business.DTOs;
using Rango.Business.Interfaces.Repositories;
using Rango.Business.Interfaces.Services;
using Rango.Business.Models;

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
            var candidates = await _usersRepository.GetAllByEmailAsync(email.Trim());

            // password_hash em BCrypt (no Postgres: crypt('senha', gen_salt('bf')))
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
}
