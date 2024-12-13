using Lab5.Application.Contracts.Authentication;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.Logout;

public class LogoutScenario : IScenario
{
    private readonly IAuthenticationService _authenticationService;

    public LogoutScenario(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    public string Name => "Log out";

    public bool Run()
    {
        bool result = AnsiConsole.Prompt(new SelectionPrompt<bool>()
            .Title("Do you want to log out?")
            .AddChoices(true, false)
            .UseConverter(s => s ? "YES" : "NO"));

        if (!result)
            return true;

        _authenticationService.Logout();

        return true;
    }
}