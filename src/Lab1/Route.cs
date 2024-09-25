using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Services;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Route
{
    private IList<IRouteSection> Sections { get; }

    private double EndSpeedLimit { get; }

    public Route(double endSpeedLimit, IList<IRouteSection> sections)
    {
        EndSpeedLimit = endSpeedLimit;
        Sections = sections;
    }

    public RouteResult Travel(Train train, RouteService routeService)
    {
        double totalTime = 0;
        foreach (IRouteSection section in Sections)
        {
            (bool success, double time) = section.Travel(train, routeService);
            if (!success) return new RouteResult.Failure("can't finish this route");
            totalTime += time;
        }

        if (train.Speed > EndSpeedLimit) return new RouteResult.Failure("can't finish this route");

        return new RouteResult.Success(totalTime);
    }
}