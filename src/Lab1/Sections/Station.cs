using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Sections;

public class Station : IRouteSection
{
    private readonly double? _maxAllowedSpeed;

    private readonly double? _boardingTime;

    public Station(double? boardingTime, double? maxAllowedSpeed)
    {
        _boardingTime = boardingTime > 0 ? boardingTime : null;
        _maxAllowedSpeed = maxAllowedSpeed;
    }

    public TravelResult Travel(Train train)
    {
        if (_boardingTime is null || _maxAllowedSpeed is null) return new TravelResult.Failure("Invalid argument");
        if (train.Speed > _maxAllowedSpeed) return new TravelResult.Failure("Speed is more than max allowed");

        return new TravelResult.Success(_boardingTime.Value);
    }
}