using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.Operations;
using Spectre.Console;

namespace Lab5.Presentation.Console.Scenarios.OperationHistory;

public class AdminOperationHistoryScenario : IScenario
{
    private readonly IAdminService _adminService;

    public AdminOperationHistoryScenario(IAdminService adminService)
    {
        _adminService = adminService;
    }

    public string Name => "Show account operation history";

    public bool Run()
    {
        long id = AnsiConsole.Ask<long>("Enter account id: ");
        int count = AnsiConsole.Ask<int>("Enter max operations count: ");

        ServiceOperationResult result = _adminService.GetOperationHistoryById(id, count);

        switch (result)
        {
            case ServiceOperationResult.Success<IEnumerable<OperationLog>> success:
                AnsiConsole.Decoration = Decoration.Bold;
                AnsiConsole.WriteLine("Operation history:");
                AnsiConsole.Decoration = Decoration.None;

                foreach (OperationLog log in success.Data)
                {
                    AnsiConsole.WriteLine(log.ToString());
                }

                break;
            case ServiceOperationResult.Fail fail:
                AnsiConsole.WriteLine(fail.Message);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(result), "Unexpected result");
        }

        AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices("OK"));

        return true;
    }
}