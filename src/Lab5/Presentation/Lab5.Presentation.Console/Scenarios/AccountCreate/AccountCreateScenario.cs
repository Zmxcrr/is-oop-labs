using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Models.Accounts;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.AccountCreate;

public class AccountCreateScenario : IScenario
{
    private readonly IAccountService _accountService;

    public AccountCreateScenario(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public string Name => "Create new account";

    public bool Run()
    {
        bool answer = AnsiConsole.Prompt(new SelectionPrompt<bool>()
            .Title("Do you want to create new account?")
            .AddChoices(true, false)
            .UseConverter(s => s ? "YES" : "NO"));
        AnsiConsole.Clear();

        if (!answer)
            return true;

        bool confirmed = false;
        int pin = AnsiConsole.Ask<int>("Enter PinCode\n");
        AnsiConsole.Clear();
        int confirm = AnsiConsole.Ask<int>("Confirm your PinCode\n");
        AnsiConsole.Clear();
        if (pin == confirm)
            confirmed = true;

        while (!confirmed)
        {
            pin = AnsiConsole.Ask<int>("Enter PinCode\n");
            AnsiConsole.Clear();
            confirm = AnsiConsole.Ask<int>("Confirm your PinCode\n");
            AnsiConsole.Clear();
            if (pin == confirm)
                confirmed = true;
        }

        ServiceOperationResult result = _accountService.CreateAccount(new PinCode(pin));
        string message = result switch
        {
            ServiceOperationResult.Success<long> success => $"Account successfully created, ID: {success.Data}",
            ServiceOperationResult.Fail fail => fail.Message,
            _ => throw new ArgumentOutOfRangeException(nameof(result), "Unexpected result"),
        };

        AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title(message)
            .AddChoices("OK"));
        return true;
    }
}