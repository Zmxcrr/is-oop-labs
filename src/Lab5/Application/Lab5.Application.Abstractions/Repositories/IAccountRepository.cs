using Lab5.Application.Models.Accounts;

namespace Lab5.Application.Abstractions.Repositories;

public interface IAccountRepository
{
    Task<Account?> FindAccountById(long accountId);

    Task<long> AddAccountAsync(Account account);

    Task<bool> SetPinCodeAsync(long accountId, int newPinCode);
}