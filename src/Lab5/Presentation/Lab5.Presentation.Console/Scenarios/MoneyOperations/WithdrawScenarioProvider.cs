using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.Users;
using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Console.Scenarios.MoneyOperations;

public class WithdrawScenarioProvider : IScenarioProvider
{
    private readonly ICurrentUserService _currentUserService;
    private readonly INormalUserService _normalUserService;

    public WithdrawScenarioProvider(ICurrentUserService currentUserService, INormalUserService normalUserService)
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

        scenario = new WithdrawScenario(_normalUserService);
        return true;
    }
}