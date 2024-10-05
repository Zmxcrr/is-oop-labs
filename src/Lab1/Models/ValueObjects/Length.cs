namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class Length
{
    public double Value { get; }

    public Length(double value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Value cannot be negative.", nameof(value));
        }

        Value = value;
    }
}