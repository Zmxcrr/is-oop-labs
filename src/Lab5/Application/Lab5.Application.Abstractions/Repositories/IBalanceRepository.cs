using Lab5.Application.Models.MoneyModel;

namespace Lab5.Application.Abstractions.Repositories;

public interface IBalanceRepository
{
    Task<Money?> FindBalanceByAccountIdAsync(long accountId);

    Task<bool> SetBalanceAsync(long accountId, Money money);
}