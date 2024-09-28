namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class Force
{
    public double Value { get; }

    public Force(double value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Value cannot be negative.", nameof(value));
        }

        Value = value;
    }
}