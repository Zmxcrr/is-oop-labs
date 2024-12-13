using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.MoneyModel;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.MoneyOperations;

public class DepositScenario : IScenario
{
    private readonly INormalUserService _normalUserService;

    public DepositScenario(INormalUserService normalUserService)
    {
        _normalUserService = normalUserService;
    }

    public string Name => "Deposit money";

    public bool Run()
    {
        decimal value = AnsiConsole.Ask<decimal>("Enter amount of money to deposit: ");

        var money = new Money(value);

        MoneyOperationResult result = _normalUserService.Deposit(money);
        string message = result switch
        {
            MoneyOperationResult.Success => $"You successfully deposit {money}$",
            MoneyOperationResult.Fail fail => fail.Message,
            _ => throw new ArgumentOutOfRangeException(nameof(result), "Unexpected result"),
        };

        AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title(message)
            .AddChoices("OK"));

        return true;
    }
}