using Lab5.Application.Models.Accounts;
using Lab5.Application.Models.MoneyModel;

namespace Lab5.Application.Contracts.Accounts;

public interface IAccountService
{
    ServiceOperationResult FindBalanceById(long accountId);

    MoneyOperationResult DepositToAccountId(long accountId, Money money);

    MoneyOperationResult WithdrawFromAccountId(long accountId, Money money);

    ServiceOperationResult CreateAccount(PinCode pinCode);

    ServiceOperationResult ChangePinCode(long accountId, PinCode newPinCode);
}