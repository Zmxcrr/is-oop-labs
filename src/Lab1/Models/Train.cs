namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class Train
{
    public double Speed { get; private set; } = 0;

    private double Acceleration { get; set; } = 0;

    private readonly double? _mass;

    private readonly double? _maxForce;

    private readonly double? _precision;

    public bool IsNullable()
    {
        return _mass is null || _maxForce is null || _precision is null;
    }

    public Train(double? mass, double maxForce, double? precision)
    {
        _mass = mass > 0 ? mass : null;
        _maxForce = maxForce;
        _precision = precision > 0 ? precision : null;
    }

    public bool ApplyForce(double force)
    {
        if (_maxForce is null || Math.Abs(force) > _maxForce) return false;
        if (_mass is null) return false;

        Acceleration = force / _mass.Value;
        return true;
    }

    public TravelResult CalculateTravelTime(double distance)
    {
        if (_mass is null || _maxForce is null || _precision is null)
            return new TravelResult.Failure("Invalid train parameters");

        double time = 0;

        while (distance > 0)
        {
            double newSpeed = Speed + (Acceleration * _precision.Value);
            if (newSpeed < 0) return new TravelResult.Failure("Speed must be greater than zero");

            double travelDistance = newSpeed * _precision.Value;
            distance -= travelDistance;
            time += _precision.Value;
            Speed = newSpeed;

            if (Speed == 0 && Acceleration == 0) return new TravelResult.Failure("Speed must be greater than zero");
        }

        return new TravelResult.Success(time);
    }
}