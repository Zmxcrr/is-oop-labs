using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.Accounts;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.PinCodeChange;

public class AdminPinCodeChangeScenario : IScenario
{
    private readonly IAdminService _adminService;

    public AdminPinCodeChangeScenario(IAdminService adminService)
    {
        _adminService = adminService;
    }

    public string Name => "Change account PinCode";

    public bool Run()
    {
        long id = AnsiConsole.Ask<long>("Enter account id: ");
        int newPinCode = AnsiConsole.Ask<int>("Enter new PinCode");

        ServiceOperationResult result = _adminService.ChangeAccountPinCode(id, new PinCode(newPinCode));
        string message = result switch
        {
            ServiceOperationResult.Success => $"PinCode changed successfully to {newPinCode}",
            ServiceOperationResult.NotFound => "Account not found",
            ServiceOperationResult.Fail fail => fail.Message,
            _ => throw new ArgumentOutOfRangeException(nameof(result), "Unexpected result"),
        };

        AnsiConsole.Clear();
        AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title(message)
            .AddChoices("OK"));

        return true;
    }
}