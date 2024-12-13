using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.MoneyModel;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.Balance;

public class AdminGetBalanceScenario : IScenario
{
    private readonly IAdminService _adminService;

    public AdminGetBalanceScenario(IAdminService adminService)
    {
        _adminService = adminService;
    }

    public string Name => "Check account balance";

    public bool Run()
    {
        long id = AnsiConsole.Ask<long>("Enter account id");

        ServiceOperationResult result = _adminService.FindBalanceByAccountId(id);
        string message = result switch
        {
            ServiceOperationResult.Success<Money> success => $"Account {id}, Balance: {success.Data}$",
            ServiceOperationResult.NotFound => $"Account id:{id}  not found",
            ServiceOperationResult.Fail fail => fail.Message,
            _ => throw new ArgumentOutOfRangeException(nameof(result), "Unexpected result"),
        };

        AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title(message)
            .AddChoices("OK"));

        return true;
    }
}