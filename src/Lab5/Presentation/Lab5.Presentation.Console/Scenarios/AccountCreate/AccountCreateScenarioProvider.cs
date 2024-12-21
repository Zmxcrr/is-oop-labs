using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Users;
using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Console.Scenarios.AccountCreate;

public class AccountCreateScenarioProvider : IScenarioProvider
{
    private readonly ICurrentUserService _currentUser;
    private readonly IAccountService _accountService;

    public AccountCreateScenarioProvider(ICurrentUserService currentUser, IAccountService accountService)
    {
        _currentUser = currentUser;
        _accountService = accountService;
    }

    public bool TryGetScenario([NotNullWhen(true)] out IScenario? scenario)
    {
        if (_currentUser.User is not null)
        {
            scenario = null;
            return false;
        }

        scenario = new AccountCreateScenario(_accountService);
        return true;
    }
}