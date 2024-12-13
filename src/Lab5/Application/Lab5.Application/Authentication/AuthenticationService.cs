using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Contracts.Authentication;
using Lab5.Application.Models.Accounts;
using Lab5.Application.Models.Users;
using Lab5.Application.Users;

namespace Lab5.Application.Authentication;

internal class AuthenticationService : IAuthenticationService
{
    private readonly IAccountRepository _accountRepository;
    private readonly CurrentUserService _currentUserService;
    private readonly string _adminPassword;

    public AuthenticationService(string password, IAccountRepository accountRepository, CurrentUserService currentUserService)
    {
        _adminPassword = password;
        _accountRepository = accountRepository;
        _currentUserService = currentUserService;
    }

    public LoginResult LoginNormal(long id, PinCode pin)
    {
        Account? account = _accountRepository.FindAccountById(id).GetAwaiter().GetResult();

        if (account is null)
            return new LoginResult.NotFound();

        if (!account.PinCode.Value.Equals(pin.Value))
            return new LoginResult.Fail("incorrect pincode");

        _currentUserService.User = new User.Normal(account);
        return new LoginResult.Success();
    }

    public LoginResult LoginAdmin(string password)
    {
        if (!password.Equals(_adminPassword, StringComparison.Ordinal))
            return new LoginResult.Fail("incorrect password");

        _currentUserService.User = new User.Admin();
        return new LoginResult.Success();
    }

    public void Logout()
    {
        _currentUserService.User = null;
    }
}