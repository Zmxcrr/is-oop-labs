namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class Time
{
    public double Value { get; }

    public Time(double value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Value cannot be negative.", nameof(value));
        }

        Value = value;
    }
}