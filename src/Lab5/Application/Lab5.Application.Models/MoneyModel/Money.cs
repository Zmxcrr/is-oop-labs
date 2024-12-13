using System.Globalization;

namespace Lab5.Application.Models.MoneyModel;

public class Money
{
    public Money(decimal amount)
    {
        if (Amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Money can't be negative");
        Amount = amount;
    }

    public decimal Amount { get; private set; }

    public bool Equals(Money other)
    {
        return Amount == other.Amount;
    }

    public void Increase(Money value)
    {
        Amount += value.Amount;
    }

    public void Decrease(Money value)
    {
        Amount -= value.Amount;
        if (Amount < 0)
            throw new ArgumentOutOfRangeException(nameof(value), "Cant decrease more than current value");
    }

    public override string ToString()
    {
        return Amount.ToString(CultureInfo.CurrentCulture);
    }
}