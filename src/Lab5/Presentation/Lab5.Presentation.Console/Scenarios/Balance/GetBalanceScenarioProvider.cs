using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.Users;
using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Console.Scenarios.Balance;

public class GetBalanceScenarioProvider : IScenarioProvider
{
    private readonly ICurrentUserService _currentUserService;
    private readonly INormalUserService _normalUserService;
    private readonly IAdminService _adminService;

    public GetBalanceScenarioProvider(ICurrentUserService currentUserService, IAdminService adminService, INormalUserService normalUserService)
    {
        _currentUserService = currentUserService;
        _adminService = adminService;
        _normalUserService = normalUserService;
    }

    public bool TryGetScenario([NotNullWhen(true)]out IScenario? scenario)
    {
        switch (_currentUserService.User)
        {
            case User.Normal:
                scenario = new NormalUserGetBalanceScenario(_normalUserService);
                return true;
            case User.Admin:
                scenario = new AdminGetBalanceScenario(_adminService);
                return true;
            default:
                scenario = null;
                return false;
        }
    }
}