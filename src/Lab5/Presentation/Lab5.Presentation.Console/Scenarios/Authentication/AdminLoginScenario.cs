using Lab5.Application.Contracts.Authentication;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.Authentication;

public class AdminLoginScenario : IScenario
{
    private readonly IAuthenticationService _authenticationService;

    public AdminLoginScenario(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    public string Name => "Admin login";

    public bool Run()
    {
        string password = AnsiConsole.Console.Ask<string>("Enter admin password");

        LoginResult result = _authenticationService.LoginAdmin(password);

        string message;
        switch (result)
        {
            case LoginResult.Fail:
                AnsiConsole.Console.WriteLine($"Password is incorrect");
                return false;
            case LoginResult.Success:
                message = "Logged in as admin successfully";
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(result), "Unexpected result of admin login");
        }

        AnsiConsole.Console.WriteLine(message);
        AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices("OK"));
        return true;
    }
}