using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.Users;
using System.Diagnostics.CodeAnalysis;

namespace Lab5.Presentation.Console.Scenarios.PinCodeChange;

public class ChangePinCodeScenarioProvider : IScenarioProvider
{
    private readonly ICurrentUserService _currentUserService;
    private readonly INormalUserService _normalUserService;
    private readonly IAdminService _adminService;

    public ChangePinCodeScenarioProvider(ICurrentUserService currentUserService, INormalUserService normalUserService, IAdminService adminService)
    {
        _currentUserService = currentUserService;
        _normalUserService = normalUserService;
        _adminService = adminService;
    }

    public bool TryGetScenario([NotNullWhen(true)] out IScenario? scenario)
    {
        if (_currentUserService.User is null)
        {
            scenario = null;
            return false;
        }

        switch (_currentUserService.User)
        {
            case User.Normal:
                scenario = new NormalUserPinCodeChangeScenario(_normalUserService);
                return true;
            case User.Admin:
                scenario = new AdminPinCodeChangeScenario(_adminService);
                return true;
            default:
                throw new ArgumentOutOfRangeException("scenario", nameof(_currentUserService.User));
        }
    }
}