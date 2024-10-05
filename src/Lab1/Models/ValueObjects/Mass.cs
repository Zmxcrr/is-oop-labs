namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public sealed record Mass
{
    public double Value { get; }

    public Mass(double value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Value cannot be negative.", nameof(value));
        }

        Value = value;
    }
}