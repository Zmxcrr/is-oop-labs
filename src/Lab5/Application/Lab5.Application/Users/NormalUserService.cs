using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Operations;
using Lab5.Application.Contracts.Users;
using Lab5.Application.Models.Accounts;
using Lab5.Application.Models.MoneyModel;
using Lab5.Application.Models.Operations;
using Lab5.Application.Models.Users;

namespace Lab5.Application.Users;

public class NormalUserService : INormalUserService
{
    private readonly IAccountService _accountService;
    private readonly IOperationService _operationService;
    private readonly CurrentUserService _currentUserService;

    public NormalUserService(CurrentUserService userService, IAccountService accountService, IOperationService operationService)
    {
        _accountService = accountService;
        _operationService = operationService;
        _currentUserService = userService;
    }

    public ServiceOperationResult Balance()
    {
        CheckCurrentUser(out User.Normal normal);
        return _accountService.FindBalanceById(normal.Account.Id);
    }

    public MoneyOperationResult Deposit(Money money)
    {
        CheckCurrentUser(out User.Normal normal);

        MoneyOperationResult result = _accountService.DepositToAccountId(normal.Account.Id, money);

        _operationService.CreateOperationLog(normal.Account.Id, OperationType.Deposit, money, result);

        return result;
    }

    public MoneyOperationResult Withdraw(Money money)
    {
        CheckCurrentUser(out User.Normal normal);

        MoneyOperationResult result = _accountService.WithdrawFromAccountId(normal.Account.Id, money);

        _operationService.CreateOperationLog(normal.Account.Id, OperationType.Withdrawal, money, result);

        return result;
    }

    public ServiceOperationResult ChangePinCode(PinCode newPinCode)
    {
        CheckCurrentUser(out User.Normal normal);

        return _accountService.ChangePinCode(normal.Account.Id, newPinCode);
    }

    public ServiceOperationResult GetOperationHistory(int count)
    {
        CheckCurrentUser(out User.Normal normal);

        if (count <= 0)
        {
            return new ServiceOperationResult.Fail("Max count must be a positive integer");
        }

        IEnumerable<OperationLog> history = _operationService.OperationLogsByAccountId(normal.Account.Id, count);
        return new ServiceOperationResult.Success<IEnumerable<OperationLog>>(history);
    }

    private void CheckCurrentUser(out User.Normal user)
    {
        if (_currentUserService.User is not User.Normal normal)
            throw new ArgumentNullException("user", nameof(_currentUserService.User));

        user = normal;
    }
}