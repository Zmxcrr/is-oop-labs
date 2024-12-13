using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.MoneyModel;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.Balance;

public class NormalUserGetBalanceScenario : IScenario
{
    private readonly INormalUserService _normalUserService;

    public NormalUserGetBalanceScenario(INormalUserService normalUserService)
    {
        _normalUserService = normalUserService;
    }

    public string Name => "Check balance";

    public bool Run()
    {
        ServiceOperationResult result = _normalUserService.Balance();
        string message = result switch
        {
            ServiceOperationResult.Success<Money> success => $"Current balance: {success.Data}$",
            ServiceOperationResult.Fail fail => fail.Message,
            _ => throw new ArgumentOutOfRangeException(nameof(result), "Unexpected result"),
        };

        AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title(message)
            .AddChoices("OK"));

        return true;
    }
}