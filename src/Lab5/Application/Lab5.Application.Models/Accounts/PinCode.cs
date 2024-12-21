namespace Lab5.Application.Models.Accounts;

public class PinCode
{
    private const int LowerBound = 0;
    private const int UpperBound = 9999;

    public PinCode(int value)
    {
        if (value is < LowerBound or > UpperBound)
        {
            throw new ArgumentOutOfRangeException(
                nameof(value),
                $"Pin code must be an integer between {LowerBound} and {UpperBound}");
        }

        Value = value;
    }

    public int Value { get; }
}