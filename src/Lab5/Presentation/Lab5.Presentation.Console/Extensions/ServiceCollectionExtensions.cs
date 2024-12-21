using Lab5.Presentation.Console.Scenarios.AccountCreate;
using Lab5.Presentation.Console.Scenarios.Authentication;
using Lab5.Presentation.Console.Scenarios.Balance;
using Lab5.Presentation.Console.Scenarios.Logout;
using Lab5.Presentation.Console.Scenarios.MoneyOperations;
using Lab5.Presentation.Console.Scenarios.OperationHistory;
using Lab5.Presentation.Console.Scenarios.PinCodeChange;
using Microsoft.Extensions.DependencyInjection;

namespace Lab5.Presentation.Console.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPresentationConsole(this IServiceCollection collection)
    {
        collection.AddScoped<IScenarioProvider, LoginScenarioProvider>();

        collection.AddScoped<IScenarioProvider, GetBalanceScenarioProvider>();
        collection.AddScoped<IScenarioProvider, DepositScenarioProvider>();
        collection.AddScoped<IScenarioProvider, WithdrawScenarioProvider>();

        collection.AddScoped<IScenarioProvider, OperationHistoryScenarioProvider>();
        collection.AddScoped<IScenarioProvider, ChangePinCodeScenarioProvider>();
        collection.AddScoped<IScenarioProvider, AccountCreateScenarioProvider>();

        collection.AddScoped<IScenarioProvider, LogoutScenarioProvider>();

        collection.AddScoped<ScenarioRunner>();
        return collection;
    }
}