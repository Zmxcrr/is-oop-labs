using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.Users;
using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Console.Scenarios.OperationHistory;

public class OperationHistoryScenarioProvider : IScenarioProvider
{
    private readonly INormalUserService _normalUserService;
    private readonly IAdminService _adminService;
    private readonly ICurrentUserService _currentUserService;

    public OperationHistoryScenarioProvider(INormalUserService normalUserService, ICurrentUserService currentUserService, IAdminService adminService)
    {
        _normalUserService = normalUserService;
        _currentUserService = currentUserService;
        _adminService = adminService;
    }

    public bool TryGetScenario([NotNullWhen(true)] out IScenario? scenario)
    {
        switch (_currentUserService.User)
        {
            case User.Normal:
                scenario = new NormalUserOperationHistoryScenario(_normalUserService);
                return true;
            case User.Admin:
                scenario = new AdminOperationHistoryScenario(_adminService);
                return true;
            default:
                scenario = null;
                return false;
        }
    }
}