using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Models.Accounts;
using Lab5.Application.Models.MoneyModel;

namespace Lab5.Application.Contracts.Users;

public interface INormalUserService
{
    ServiceOperationResult Balance();

    MoneyOperationResult Deposit(Money money);

    MoneyOperationResult Withdraw(Money money);

    ServiceOperationResult ChangePinCode(PinCode newPinCode);

    ServiceOperationResult GetOperationHistory(int count);
}