namespace Lab5.Application.Models.Operations;

public record OperationLog(
    long Id, DateTime TimeStamp, long AccountId, MoneyModel.Money Money, OperationType OperationType, OperationResult Result)
{
    public override string ToString()
    {
        char operation = OperationType switch
        {
            OperationType.Deposit => '+',
            OperationType.Withdrawal => '-',
            _ => ' ',
        };

        return $"ID: {Id}, Date: {TimeStamp}, {operation}{Money.Amount}$, Status: {Result}";
    }
}