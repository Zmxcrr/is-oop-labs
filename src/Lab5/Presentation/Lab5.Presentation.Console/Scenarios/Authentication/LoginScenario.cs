using Lab5.Application.Contracts.Authentication;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.Authentication;

public class LoginScenario : IScenario
{
    private readonly IAuthenticationService _authenticationService;

    public LoginScenario(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    public string Name => "Login";

    public bool Run()
    {
        string mode = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Select login mode")
                .AddChoices("User", "Admin"));

        IScenario scenario = mode switch
        {
            "User" => new NormalUserLoginScenario(_authenticationService),
            "Admin" => new AdminLoginScenario(_authenticationService),
            _ => throw new ArgumentOutOfRangeException(nameof(mode), "Unexpected login mode"),
        };

        AnsiConsole.Clear();
        return scenario.Run();
    }
}