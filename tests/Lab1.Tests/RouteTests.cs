using Itmo.ObjectOrientedProgramming.Lab1;
using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.Sections;
using Xunit;

namespace Lab1.Tests;

public class RouteTests
{
    [Fact]
    public void Travel_PoweredTrackWithinLimitAndRegularTrack_Success()
    {
        Train train = CreateTestTrain();
        var sections = new List<IRouteSection>
        {
            CreateTestPoweredMagneticTrack(1000, 400),
            CreateTestRegularMagneticTrack(500),
        };
        Route route = CreateTestRoute(50, sections);

        RouteResult result = route.Travel(train);

        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public void Travel_PoweredTrackExceedsRouteLimit_Failure()
    {
        Train train = CreateTestTrain();
        var sections = new List<IRouteSection>
        {
            CreateTestPoweredMagneticTrack(1000, 750),
            CreateTestRegularMagneticTrack(500),
        };
        Route route = CreateTestRoute(20, sections);

        RouteResult result = route.Travel(train);

        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void Travel_PoweredTrackWithinLimitPlusStation_Success()
    {
        Train train = CreateTestTrain();

        var sections = new List<IRouteSection>
        {
            CreateTestPoweredMagneticTrack(1000, 400),
            CreateTestRegularMagneticTrack(500),
            CreateTestStation(5, 50),
            CreateTestRegularMagneticTrack(500),
        };
        Route route = CreateTestRoute(50, sections);

        RouteResult result = route.Travel(train);

        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public void Travel_PoweredTrackExceedsStationLimit_Failure()
    {
        Train train = CreateTestTrain();
        var sections = new List<IRouteSection>
        {
            CreateTestPoweredMagneticTrack(2000, 700),
            CreateTestStation(5, 50),
            CreateTestRegularMagneticTrack(500),
        };
        Route route = CreateTestRoute(100, sections);

        RouteResult result = route.Travel(train);

        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void Travel_PoweredTrackExceedsRouteLimitButWithinStationLimit_Failure()
    {
        Train train = CreateTestTrain();
        var sections = new List<IRouteSection>
        {
            CreateTestPoweredMagneticTrack(1000, 700),
            CreateTestRegularMagneticTrack(500),
            CreateTestStation(5, 700),
            CreateTestRegularMagneticTrack(500),
        };
        Route route = CreateTestRoute(50, sections);

        RouteResult result = route.Travel(train);

        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void Travel_ComplexRouteWithSpeedAdjustments_Success()
    {
        Train train = CreateTestTrain();
        var sections = new List<IRouteSection>
        {
            CreateTestPoweredMagneticTrack(1000, 600),
            CreateTestRegularMagneticTrack(500),
            CreateTestPoweredMagneticTrack(1000, -300),
            CreateTestStation(5, 50),
            CreateTestRegularMagneticTrack(500),
            CreateTestPoweredMagneticTrack(1000, 600),
            CreateTestRegularMagneticTrack(500),
            CreateTestPoweredMagneticTrack(1000, -600),
        };
        Route route = CreateTestRoute(50, sections);

        RouteResult result = route.Travel(train);

        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public void Travel_OnlyRegularTrack_Failure()
    {
        Train train = CreateTestTrain();
        var sections = new List<IRouteSection>
        {
            CreateTestRegularMagneticTrack(500),
        };
        Route route = CreateTestRoute(50, sections);

        RouteResult result = route.Travel(train);

        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void Travel_PoweredTracksWithOppositeForces_Failure()
    {
        Train train = CreateTestTrain();
        var sections = new List<IRouteSection>
        {
            CreateTestPoweredMagneticTrack(500, 200),
            CreateTestPoweredMagneticTrack(500, -400),
        };
        Route route = CreateTestRoute(50, sections);

        RouteResult result = route.Travel(train);

        Assert.IsType<RouteResult.Failure>(result);
    }

    private Station CreateTestStation(double boardingTime, double maxAllowedSpeed)
    {
        return new Station(new Time(boardingTime), new MaxAllowedSpeed(maxAllowedSpeed));
    }

    private PoweredMagneticTrack CreateTestPoweredMagneticTrack(double length, double force)
    {
        return new PoweredMagneticTrack(new Length(length), force);
    }

    private RegularMagneticTrack CreateTestRegularMagneticTrack(double length)
    {
        return new RegularMagneticTrack(new Length(length));
    }

    private Route CreateTestRoute(double maxAllowedSpeed, IList<IRouteSection> sections)
    {
        return new Route(new MaxAllowedSpeed(maxAllowedSpeed), sections);
    }

    private Train CreateTestTrain()
    {
        return new Train(new Mass(1000), new MaxForce(800), new Time(0.1));
    }
}