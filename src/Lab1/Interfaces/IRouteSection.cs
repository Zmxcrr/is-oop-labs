using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Services;

namespace Itmo.ObjectOrientedProgramming.Lab1.Interfaces;

public interface IRouteSection
{
    (bool Success, double Time) Travel(Train train, RouteService routeService);
}