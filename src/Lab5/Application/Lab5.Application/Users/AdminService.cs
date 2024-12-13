using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Operations;
using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.Accounts;
using Lab5.Application.Models.MoneyModel;
using Lab5.Application.Models.Operations;

namespace Lab5.Application.Users;

public class AdminService : IAdminService
{
    private readonly IAccountService _accountService;
    private readonly IOperationService _operationService;

    public AdminService(IAccountService accountService, IOperationService operationService)
    {
        _accountService = accountService;
        _operationService = operationService;
    }

    public ServiceOperationResult FindBalanceByAccountId(long id)
    {
        return _accountService.FindBalanceById(id);
    }

    public ServiceOperationResult ChangeAccountPinCode(long accountId, PinCode newPinCode)
    {
        return _accountService.ChangePinCode(accountId, newPinCode);
    }

    public ServiceOperationResult GetOperationHistoryById(long accountId, int count)
    {
        ServiceOperationResult result = _accountService.FindBalanceById(accountId);
        IEnumerable<OperationLog> history;
        if (result is not ServiceOperationResult.Success<Money>)
        {
            history = new List<OperationLog>();
            return new ServiceOperationResult.NotFound();
        }

        if (count < 1)
        {
            history = new List<OperationLog>();
            return new ServiceOperationResult.Fail("Max count must be a positive integer");
        }

        history = _operationService.OperationLogsByAccountId(accountId, count);
        return new ServiceOperationResult.Success<IEnumerable<OperationLog>>(history);
    }
}