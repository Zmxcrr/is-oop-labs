using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Services;

public class RouteService
{
    public bool ApplyForce(Train train, double force)
    {
        if (Math.Abs(force) > train.MaxForce) return false;
        train.Acceleration = force / train.Mass;
        return true;
    }

    public (bool Success, double Time) CalculateTravelTime(Train train, double distance)
    {
        double time = 0;

        while (distance > 0)
        {
            double newSpeed = train.Speed + (train.Acceleration * train.Precision);
            if (newSpeed < 0) return (false, time);

            double travelDistance = newSpeed * train.Precision;
            distance -= travelDistance;
            time += train.Precision;
            train.Speed = newSpeed;

            if (train.Speed == 0 && train.Acceleration == 0) return (false, time);
        }

        return (true, time);
    }
}