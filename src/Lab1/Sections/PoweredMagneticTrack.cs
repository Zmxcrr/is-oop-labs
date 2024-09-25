using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Services;

namespace Itmo.ObjectOrientedProgramming.Lab1.Sections;

public class PoweredMagneticTrack : IRouteSection
{
    private double Length { get; }

    private double Force { get; }

    public PoweredMagneticTrack(double length, double force)
    {
        Length = length;
        Force = force;
    }

    public (bool Success, double Time) Travel(Train train, RouteService routeService)
    {
        if (!routeService.ApplyForce(train, Force)) return (false, 0);
        return routeService.CalculateTravelTime(train, Length);
    }
}