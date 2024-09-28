using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Sections;

public class Station : IRouteSection
{
    private readonly MaxAllowedSpeed _maxAllowedSpeed;

    private readonly Time _boardingTime;

    public Station(Time boardingTime, MaxAllowedSpeed maxAllowedSpeed)
    {
        _boardingTime = boardingTime;
        _maxAllowedSpeed = maxAllowedSpeed;
    }

    public SectionResult Travel(Train train)
    {
        return train.Speed > _maxAllowedSpeed.Value
            ? new SectionResult.Failure("Speed is more than max allowed")
            : new SectionResult.Success(_boardingTime.Value);
    }
}