using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Services;

namespace Itmo.ObjectOrientedProgramming.Lab1.Sections;

public class Station : IRouteSection
{
    private double MaxAllowedSpeed { get; }

    private double BoardingTime { get; }

    public Station(double boardingTime, double maxAllowedSpeed)
    {
        BoardingTime = boardingTime;
        MaxAllowedSpeed = maxAllowedSpeed;
    }

    public (bool Success, double Time) Travel(Train train, RouteService routeService)
    {
        if (train.Speed > MaxAllowedSpeed) return (false, 0);

        return (true, BoardingTime);
    }
}