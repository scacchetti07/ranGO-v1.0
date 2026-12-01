using System.Threading.Tasks;
using Rango.App.Services;
using Rango.Business.Interfaces.Services;

namespace Rango.App.ViewModels;

public class LoginPageViewModel : ViewModelBase
{
    private readonly IUsersService _usersService;
    private readonly IUserSession _session;

    public LoginPageViewModel(IUsersService usersService, IUserSession session)
    {
        _usersService = usersService;
        _session = session;
    }

    /// <summary>Autentica pelo e-mail/senha e guarda o usuário (e seu restaurante) na sessão.</summary>
    /// <returns>null em caso de sucesso, ou a mensagem de erro para exibir.</returns>
    public async Task<string?> LoginAsync(string email, string password)
    {
        var response = await _usersService.Login(email, password);
        if (!response.isValid || response.data is null)
            return response.message;

        _session.SignIn(response.data);
        return null;
    }
}
