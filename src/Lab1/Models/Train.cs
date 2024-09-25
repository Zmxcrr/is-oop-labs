namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public record Train(double Mass, double MaxForce, double Precision)
{
    public double Speed { get; set; } = 0;

    public double Acceleration { get; set; } = 0;
}