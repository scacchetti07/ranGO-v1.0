using System;
using Rango.Business.Models;

namespace Rango.App.Services;

/// <summary>Guarda o usuário autenticado (e o restaurante dele) enquanto o app estiver aberto.</summary>
public interface IUserSession
{
    Users? CurrentUser { get; }
    bool IsAuthenticated { get; }

    /// <summary>Restaurante do usuário logado. Lança exceção se não houver login.</summary>
    Guid RestaurantId { get; }

    void SignIn(Users user);
    void SignOut();
}

public class UserSession : IUserSession
{
    public Users? CurrentUser { get; private set; }

    public bool IsAuthenticated => CurrentUser is not null;

    public Guid RestaurantId => CurrentUser?.RestaurantId
        ?? throw new InvalidOperationException("Nenhum usuário autenticado.");

    public void SignIn(Users user) => CurrentUser = user;

    public void SignOut() => CurrentUser = null;
}
