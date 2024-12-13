using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.Users;
using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Console.Scenarios.MoneyOperations;

public class DepositScenarioProvider : IScenarioProvider
{
    private readonly ICurrentUserService _currentUserService;
    private readonly INormalUserService _normalUserService;

    public DepositScenarioProvider(ICurrentUserService currentUserService, INormalUserService normalUserService)
    {
        _currentUserService = currentUserService;
        _normalUserService = normalUserService;
    }

    public bool TryGetScenario([NotNullWhen(true)] out IScenario? scenario)
    {
        if (_currentUserService.User is not User.Normal)
        {
            scenario = null;
            return false;
        }

        scenario = new DepositScenario(_normalUserService);
        return true;
    }
}