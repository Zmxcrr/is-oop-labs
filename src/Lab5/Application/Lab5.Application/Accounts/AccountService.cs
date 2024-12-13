using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Models.Accounts;
using Lab5.Application.Models.MoneyModel;

namespace Lab5.Application.Accounts;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepository;
    private readonly IBalanceRepository _balanceRepository;

    public AccountService(IAccountRepository accountRepository, IBalanceRepository balanceRepository)
    {
        _accountRepository = accountRepository;
        _balanceRepository = balanceRepository;
    }

    public ServiceOperationResult FindBalanceById(long accountId)
    {
        Money? balance = _balanceRepository.FindBalanceByAccountIdAsync(accountId).GetAwaiter().GetResult();

        return balance switch
        {
            not null => new ServiceOperationResult.Success<Money>(balance),
            _ => new ServiceOperationResult.NotFound(),
        };
    }

    public MoneyOperationResult DepositToAccountId(long accountId, Money money)
    {
        Money? currentBalance = _balanceRepository.FindBalanceByAccountIdAsync(accountId).GetAwaiter().GetResult();

        if (currentBalance is null)
            return new MoneyOperationResult.Fail($"Account {accountId} not found");

        currentBalance.Increase(money);

        if (_balanceRepository.SetBalanceAsync(accountId, currentBalance).GetAwaiter().GetResult())
            return new MoneyOperationResult.Success();

        return new MoneyOperationResult.Fail("Failed to deposit money");
    }

    public MoneyOperationResult WithdrawFromAccountId(long accountId, Money money)
    {
        Money? currentBalance = _balanceRepository.FindBalanceByAccountIdAsync(accountId).GetAwaiter().GetResult();

        if (currentBalance is null)
            return new MoneyOperationResult.Fail($"Account {accountId} not found");

        if (currentBalance.Amount < money.Amount)
            return new MoneyOperationResult.NotEnoughMoney(currentBalance);

        currentBalance.Decrease(money);
        if (_balanceRepository.SetBalanceAsync(accountId, currentBalance).GetAwaiter().GetResult())
            return new MoneyOperationResult.Success();

        return new MoneyOperationResult.Fail("Failed to withdraw money");
    }

    public ServiceOperationResult CreateAccount(PinCode pinCode)
    {
        var account = new Account(-1, pinCode);
        long id = _accountRepository.AddAccountAsync(account).GetAwaiter().GetResult();

        return new ServiceOperationResult.Success<long>(id);
    }

    public ServiceOperationResult ChangePinCode(long accountId, PinCode newPinCode)
    {
        Account? account = _accountRepository.FindAccountById(accountId).GetAwaiter().GetResult();

        if (account is null)
            return new ServiceOperationResult.NotFound();

        bool result = _accountRepository.SetPinCodeAsync(accountId, newPinCode.Value).GetAwaiter().GetResult();
        return result
            ? new ServiceOperationResult.Success()
            : new ServiceOperationResult.Fail("Failed to change pincode");
    }
}