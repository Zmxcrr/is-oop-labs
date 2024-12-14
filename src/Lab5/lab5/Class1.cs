using Lab5.Application.Extensions;
using Lab5.Infrastructure.DataAccess.Extensions;
using Lab5.Presentation.Console;
using Lab5.Presentation.Console.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

namespace Lab5;

public static class Class1
{
    public static void Main()
    {
        var collection = new ServiceCollection();

        const string password = "postgres";

        collection
            .AddApplication(password)
            .AddInfrastructureDataAccess(configuration =>
            {
                configuration.Host = "localhost";
                configuration.Port = 6432;
                configuration.Username = "postgres";
                configuration.Password = "postgres";
                configuration.Database = "postgres";
                configuration.SslMode = "Prefer";
            })
            .AddPresentationConsole();

        ServiceProvider provider = collection.BuildServiceProvider();

        using IServiceScope scope = provider.CreateScope();

        scope.UseInfrastructureDataAccess();

        ScenarioRunner runner = scope.ServiceProvider.GetRequiredService<ScenarioRunner>();

        AnsiConsole.Clear();
        while (runner.Run())
            AnsiConsole.Clear();
    }
}