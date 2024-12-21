using Lab5.Application.Models.Accounts;

namespace Lab5.Application.Contracts.Authentication;

public interface IAuthenticationService
{
    LoginResult LoginNormal(long id, PinCode pin);

    LoginResult LoginAdmin(string password);

    void Logout();
}