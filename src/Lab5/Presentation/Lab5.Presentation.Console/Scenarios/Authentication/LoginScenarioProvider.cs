using Lab5.Application.Contracts.Authentication;
using Lab5.Application.Contracts.Users;
using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Console.Scenarios.Authentication;

public class LoginScenarioProvider : IScenarioProvider
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuthenticationService _authenticationService;

    public LoginScenarioProvider(ICurrentUserService currentUserService, IAuthenticationService authenticationService)
    {
        _currentUserService = currentUserService;
        _authenticationService = authenticationService;
    }

    public bool TryGetScenario([NotNullWhen(true)]out IScenario? scenario)
    {
        if (_currentUserService.User is null)
        {
            scenario = new LoginScenario(_authenticationService);
            return true;
        }

        scenario = null;
        return false;
    }
}