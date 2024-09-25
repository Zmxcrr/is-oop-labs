using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Services;

namespace Itmo.ObjectOrientedProgramming.Lab1.Sections;

public class RegularMagneticTrack : IRouteSection
{
    public double Length { get; }

    public RegularMagneticTrack(double length)
    {
        Length = length;
    }

    public (bool Success, double Time) Travel(Train train, RouteService routeService)
    {
        return routeService.CalculateTravelTime(train, Length);
    }
}