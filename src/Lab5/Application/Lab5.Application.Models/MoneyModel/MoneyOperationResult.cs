namespace Lab5.Application.Models.MoneyModel;

public abstract record MoneyOperationResult
{
    private MoneyOperationResult() { }

    public sealed record Fail(string Message) : MoneyOperationResult;

    public sealed record NotEnoughMoney(Money Money) : MoneyOperationResult;

    public sealed record Success : MoneyOperationResult;
}