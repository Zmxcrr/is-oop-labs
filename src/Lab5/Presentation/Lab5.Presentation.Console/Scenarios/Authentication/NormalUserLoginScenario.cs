using Lab5.Application.Contracts.Authentication;
using Lab5.Application.Models.Accounts;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.Authentication;

public class NormalUserLoginScenario : IScenario
{
    private readonly IAuthenticationService _authenticationService;

    public NormalUserLoginScenario(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    public string Name => "User login";

    public bool Run()
    {
        long accountId = AnsiConsole.Ask<long>("Enter you account id");
        int pin = AnsiConsole.Ask<int>("Enter you PinCode");

        LoginResult result = _authenticationService.LoginNormal(accountId, new PinCode(pin));

        string message = result switch
        {
            LoginResult.Success => $"Logged in {accountId} account successfully",
            LoginResult.NotFound => $"{accountId} account not found",
            LoginResult.Fail fail => fail.Message,
            _ => throw new ArgumentOutOfRangeException(nameof(result), "Unexpected login result"),
        };

        AnsiConsole.Clear();
        AnsiConsole.WriteLine(message);
        AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices("OK"));
        return true;
    }
}