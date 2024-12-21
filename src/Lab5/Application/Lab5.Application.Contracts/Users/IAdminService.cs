using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Models.Accounts;

namespace Lab5.Application.Contracts.Users;

public interface IAdminService
{
    ServiceOperationResult FindBalanceByAccountId(long id);

    ServiceOperationResult ChangeAccountPinCode(long accountId, PinCode newPinCode);

    ServiceOperationResult GetOperationHistoryById(long accountId, int count);
}