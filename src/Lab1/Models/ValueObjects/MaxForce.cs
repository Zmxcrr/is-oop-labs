namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public sealed record MaxForce
{
    public double Value { get; }

    public MaxForce(double value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Value cannot be negative.", nameof(value));
        }

        Value = value;
    }
}