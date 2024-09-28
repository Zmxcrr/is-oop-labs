using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Route
{
    private readonly IList<IRouteSection> _sections;

    private readonly MaxAllowedSpeed _maxAllowedSpeed;

    public Route(MaxAllowedSpeed maxAllowedSpeed, IList<IRouteSection> sections)
    {
        _maxAllowedSpeed = maxAllowedSpeed;
        _sections = sections;
    }

    public RouteResult Travel(Train train)
    {
        double totalTime = 0;
        foreach (IRouteSection section in _sections)
        {
            SectionResult sectionResult = section.Travel(train);
            if (sectionResult is SectionResult.Success success)
            {
                totalTime += success.Time;
            }
            else if (sectionResult is SectionResult.Failure failure)
            {
                return new RouteResult.Failure("Can't finish this route: " + failure.Message);
            }
        }

        return train.Speed > _maxAllowedSpeed.Value
            ? new RouteResult.Failure("Can't finish this route: Speed exceeds end speed limit")
            : new RouteResult.Success(totalTime);
    }
}