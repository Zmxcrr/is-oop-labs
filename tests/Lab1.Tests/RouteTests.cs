using Itmo.ObjectOrientedProgramming.Lab1;
using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Sections;
using Itmo.ObjectOrientedProgramming.Lab1.Services;
using Xunit;

namespace Lab1.Tests;

public class RouteTests
{
    [Fact]
    public void Travel_PoweredTrackWithinLimitAndRegularTrack_Success()
    {
        Train train = CreateTestTrain();
        var routeService = new RouteService();
        var sections = new List<IRouteSection>
        {
            new PoweredMagneticTrack(1000, 400),
            new RegularMagneticTrack(500),
        };
        var route = new Route(50, sections);

        RouteResult result = route.Travel(train, routeService);

        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public void Travel_PoweredTrackExceedsRouteLimit_Failure()
    {
        Train train = CreateTestTrain();
        var routeService = new RouteService();
        var sections = new List<IRouteSection>
        {
            new PoweredMagneticTrack(1000, 750),
            new RegularMagneticTrack(500),
        };
        var route = new Route(20, sections);

        RouteResult result = route.Travel(train, routeService);

        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void Travel_PoweredTrackWithinLimitPlusStation_Success()
    {
        Train train = CreateTestTrain();
        var routeService = new RouteService();

        var sections = new List<IRouteSection>
        {
            new PoweredMagneticTrack(1000, 400),
            new RegularMagneticTrack(500),
            new Station(5, 50),
            new RegularMagneticTrack(500),
        };
        var route = new Route(50, sections);

        RouteResult result = route.Travel(train, routeService);

        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public void Travel_PoweredTrackExceedsStationLimit_Failure()
    {
        Train train = CreateTestTrain();
        var routeService = new RouteService();
        var sections = new List<IRouteSection>
        {
            new PoweredMagneticTrack(2000, 700),
            new Station(5, 50),
            new RegularMagneticTrack(500),
        };
        var route = new Route(100, sections);

        RouteResult result = route.Travel(train, routeService);

        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void Travel_PoweredTrackExceedsRouteLimitButWithinStationLimit_Failure()
    {
        Train train = CreateTestTrain();
        var routeService = new RouteService();
        var sections = new List<IRouteSection>
        {
            new PoweredMagneticTrack(1000, 700),
            new RegularMagneticTrack(500),
            new Station(5, 700),
            new RegularMagneticTrack(500),
        };
        var route = new Route(50, sections);

        RouteResult result = route.Travel(train, routeService);

        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void Travel_ComplexRouteWithSpeedAdjustments_Success()
    {
        Train train = CreateTestTrain();
        var routeService = new RouteService();
        var sections = new List<IRouteSection>
        {
            new PoweredMagneticTrack(1000, 600),
            new RegularMagneticTrack(500),
            new PoweredMagneticTrack(1000, -300),
            new Station(5, 50),
            new RegularMagneticTrack(500),
            new PoweredMagneticTrack(1000, 600),
            new RegularMagneticTrack(500),
            new PoweredMagneticTrack(1000, -600),
        };
        var route = new Route(50, sections);

        RouteResult result = route.Travel(train, routeService);

        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public void Travel_OnlyRegularTrack_Failure()
    {
        Train train = CreateTestTrain();
        var routeService = new RouteService();
        var sections = new List<IRouteSection>
        {
            new RegularMagneticTrack(500),
        };
        var route = new Route(50, sections);

        RouteResult result = route.Travel(train, routeService);

        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void Travel_PoweredTracksWithOppositeForces_Failure()
    {
        Train train = CreateTestTrain();
        var routeService = new RouteService();
        double length = 500;
        double force = 200;
        var sections = new List<IRouteSection>
        {
            new PoweredMagneticTrack(length, force),
            new PoweredMagneticTrack(length, -2 * force),
        };
        var route = new Route(50, sections);

        RouteResult result = route.Travel(train, routeService);

        Assert.IsType<RouteResult.Failure>(result);
    }

    private Train CreateTestTrain() => new Train(1000, 800, 0.1);
}