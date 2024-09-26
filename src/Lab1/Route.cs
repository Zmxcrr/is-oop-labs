using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Route
{
    private IList<IRouteSection> Sections { get; }

    private readonly double? _endSpeedLimit;

    public Route(double? endSpeedLimit, IList<IRouteSection> sections)
    {
        _endSpeedLimit = endSpeedLimit;
        Sections = sections;
    }

    public TravelResult Travel(Train train)
    {
        if (_endSpeedLimit is null) return new TravelResult.Failure("Invalid endSpeedLimit");
        if (train.IsNullable())
        {
            return new TravelResult.Failure("Invalid train parameters");
        }

        double totalTime = 0;
        foreach (IRouteSection section in Sections)
        {
            TravelResult sectionResult = section.Travel(train);
            if (sectionResult is TravelResult.Success success)
            {
                totalTime += success.Time;
            }
            else if (sectionResult is TravelResult.Failure failure)
            {
                return new TravelResult.Failure("Can't finish this route: " + failure.Message);
            }
        }

        if (train.Speed > _endSpeedLimit)
        {
            return new TravelResult.Failure("Can't finish this route: Speed exceeds end speed limit");
        }

        return new TravelResult.Success(totalTime);
    }
}