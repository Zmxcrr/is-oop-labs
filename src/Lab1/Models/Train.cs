namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class Train
{
    private readonly Mass _mass;

    private readonly MaxForce _maxForce;

    private readonly Time _precision;

    private double _acceleration;

    public Train(Mass mass, MaxForce maxForce, Time precision)
    {
        _acceleration = 0;
        _mass = mass;
        _maxForce = maxForce;
        _precision = precision;
        Speed = 0;
    }

    public double Speed { get; private set; }

    public bool ApplyForce(double force)
    {
        if (Math.Abs(force) > _maxForce.Value) return false;

        _acceleration = force / _mass.Value;
        return true;
    }

    public SectionResult CalculateTravelTime(double distance)
    {
        double time = 0;

        while (distance > 0)
        {
            double newSpeed = Speed + (_acceleration * _precision.Value);
            if (newSpeed < 0) return new SectionResult.Failure("Speed must be greater than zero");

            double travelDistance = newSpeed * _precision.Value;
            distance -= travelDistance;
            time += _precision.Value;
            Speed = newSpeed;

            if (Speed == 0 && _acceleration == 0) return new SectionResult.Failure("Speed must be greater than zero");
        }

        return new SectionResult.Success(time);
    }
}