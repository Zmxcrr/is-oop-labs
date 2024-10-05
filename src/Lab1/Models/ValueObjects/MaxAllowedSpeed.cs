namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class MaxAllowedSpeed
{
    public double Value { get; }

    public MaxAllowedSpeed(double value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Value cannot be negative.", nameof(value));
        }

        Value = value;
    }
}