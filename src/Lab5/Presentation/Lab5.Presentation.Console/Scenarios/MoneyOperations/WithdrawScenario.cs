using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.MoneyModel;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.MoneyOperations;

public class WithdrawScenario : IScenario
{
    private readonly INormalUserService _normalUserService;

    public WithdrawScenario(INormalUserService normalUserService)
    {
        _normalUserService = normalUserService;
    }

    public string Name => "Withdraw money";

    public bool Run()
    {
        decimal value = AnsiConsole.Ask<decimal>("Enter amount of money to withdraw: ");

        var money = new Money(value);

        MoneyOperationResult result = _normalUserService.Withdraw(money);
        string message = result switch
        {
            MoneyOperationResult.Success => $"You successfully withdraw {money}$",
            MoneyOperationResult.NotEnoughMoney current => $"Not enough money on account, balance: {current.Money}$",
            MoneyOperationResult.Fail fail => fail.Message,
            _ => throw new ArgumentOutOfRangeException(nameof(result), "Unexpected result"),
        };

        AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title(message)
            .AddChoices("OK"));

        return true;
    }
}