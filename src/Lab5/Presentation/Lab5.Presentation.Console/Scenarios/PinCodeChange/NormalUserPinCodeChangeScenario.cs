using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.Accounts;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.PinCodeChange;

public class NormalUserPinCodeChangeScenario : IScenario
{
    private readonly INormalUserService _normalUserService;

    public NormalUserPinCodeChangeScenario(INormalUserService normalUserService)
    {
        _normalUserService = normalUserService;
    }

    public string Name => "Change PinCode";

    public bool Run()
    {
        bool answer = AnsiConsole.Prompt(new SelectionPrompt<bool>()
            .Title("Do you want to change your pin-code?")
            .AddChoices(true, false)
            .UseConverter(s => s ? "YES" : "NO"));

        if (!answer)
            return true;

        AnsiConsole.Clear();
        int newPinCode = AnsiConsole.Ask<int>("Enter new PinCode: ");

        ServiceOperationResult result = _normalUserService.ChangePinCode(new PinCode(newPinCode));
        string message = result switch
        {
            ServiceOperationResult.Success => $"PinCode changed successfully to {newPinCode}",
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