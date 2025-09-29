using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class Lab1Tests
{
    [Fact]
    public void ForceUsualSuccess()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 1.0;
        var route = new Route();
        route.AddSegment(new RouteSegment(100, 300));
        route.AddSegment(new RouteSegment(100));
        route.SetMaxVelocityAtTheEnd(50);

        var sim = new Simulation(train, route, deltaTime);
        ResultOfSimulation res = sim.RunSimulation();
        Assert.True(res.Result, res.Comment);
    }

    [Fact]
    public void ExceedingTheRouteVelocityLimitFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 1.0;
        var route = new Route();
        route.AddSegment(new RouteSegment(100, 1000));
        route.AddSegment(new RouteSegment(100));
        route.SetMaxVelocityAtTheEnd(20);

        var sim = new Simulation(train, route, deltaTime);
        ResultOfSimulation res = sim.RunSimulation();
        Assert.False(res.Result);
    }

    [Fact]
    public void OneStationSuccess()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 1.0;
        var route = new Route();
        route.AddSegment(new RouteSegment(100, 1000));
        route.AddSegment(new RouteSegment(100));
        route.AddStation(new Station(50, 40));
        route.AddSegment(new RouteSegment(100));
        route.SetMaxVelocityAtTheEnd(50);

        var sim = new Simulation(train, route, deltaTime);
        ResultOfSimulation res = sim.RunSimulation();
        Assert.True(res.Result, res.Comment);
    }

    [Fact]
    public void ExceedingTheStationVelocityLimitFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 1.0;
        var route = new Route();
        route.AddSegment(new RouteSegment(100, 1000));
        route.AddStation(new Station(20, 40));
        route.AddSegment(new RouteSegment(100));
        route.SetMaxVelocityAtTheEnd(50);

        var sim = new Simulation(train, route, deltaTime);
        ResultOfSimulation res = sim.RunSimulation();
        Assert.False(res.Result);
    }

    [Fact]
    public void SuccessOnTheStationButExceedingTheRouteVelocityLimitFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 1.0;
        var route = new Route();
        route.AddSegment(new RouteSegment(100, 1000));
        route.AddStation(new Station(50, 40));
        route.AddSegment(new RouteSegment(100));
        route.SetMaxVelocityAtTheEnd(20);

        var sim = new Simulation(train, route, deltaTime);
        ResultOfSimulation res = sim.RunSimulation();
        Assert.False(res.Result);
    }

    [Fact]
    public void ComplexRouteWithAccelerationAndDecelerationSuccess()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 1.0;
        var route = new Route();
        route.AddSegment(new RouteSegment(100, 1000));
        route.AddSegment(new RouteSegment(50));
        route.AddSegment(new RouteSegment(100, -400));

        route.AddStation(new Station(30, 40));

        route.AddSegment(new RouteSegment(50));
        route.AddSegment(new RouteSegment(100, 1000));
        route.AddSegment(new RouteSegment(50));
        route.AddSegment(new RouteSegment(100, -800));

        route.SetMaxVelocityAtTheEnd(30);

        var sim = new Simulation(train, route, deltaTime);
        ResultOfSimulation res = sim.RunSimulation();
        Assert.True(res.Result, res.Comment);
    }

    [Fact]
    public void OnlyUsualFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 1.0;
        var route = new Route();
        route.AddSegment(new RouteSegment(100));

        var sim = new Simulation(train, route, deltaTime);
        ResultOfSimulation res = sim.RunSimulation();
        Assert.False(res.Result);
    }

    [Fact]
    public void UnbalancedPowerSegmentsFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.01;
        var route = new Route();

        const double segmentLength = 50;
        const double forceY = 800;

        route.AddSegment(new RouteSegment(segmentLength, forceY));
        route.AddSegment(new RouteSegment(segmentLength, -2 * forceY));

        var sim = new Simulation(train, route, deltaTime);
        ResultOfSimulation res = sim.RunSimulation();
        Assert.False(res.Result);
    }

    [Fact]
    public void AddStationWithoutSegmentsThrowsInvalidRouteConfigurationException()
    {
        var route = new Route();
        var station = new Station(50, 40);

        Assert.Throws<InvalidRouteConfigurationException>(() => route.AddStation(station));
    }

    [Fact]
    public void AddStationWithSegmentsButTwoStationsInRowThrowsInvalidRouteConfigurationException()
    {
        var route = new Route();
        route.AddSegment(new RouteSegment(100, 1000));
        route.AddStation(new Station(50, 40));
        var station = new Station(30, 20);

        Assert.Throws<InvalidRouteConfigurationException>(() => route.AddStation(station));
    }

    [Fact]
    public void TrainStopsExactlyAtRouteEnd_Success()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.00001;
        var route = new Route();
        route.AddSegment(new RouteSegment(100, 800));
        route.AddSegment(new RouteSegment(99.999, -800)); // Торможение до полной остановки с учетом погрешности
        route.SetMaxVelocityAtTheEnd(0.2);

        var sim = new Simulation(train, route, deltaTime);
        ResultOfSimulation res = sim.RunSimulation();
        Assert.True(res.Result, res.Comment);
    }

    [Fact]
    public void MaximumForceApplicationSuccess()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 1.0;
        var route = new Route();
        route.AddSegment(new RouteSegment(100, 1000)); // Максимальная сила
        route.AddSegment(new RouteSegment(50, -1001)); // Больше чем максимальное торможение
        route.SetMaxVelocityAtTheEnd(20);

        var sim = new Simulation(train, route, deltaTime);
        ResultOfSimulation res = sim.RunSimulation();
        Assert.False(res.Result);
    }

    [Fact]
    public void ZeroLengthSegment_Success()
    {
        var route = new Route();
        route.AddSegment(new RouteSegment(100, 1000));
        route.AddStation(new Station(50, 40));
        var station = new Station(30, 20);

        Assert.Throws<InvalidRouteConfigurationException>(() => route.AddStation(station));
    }

    [Fact]
    public void RouteSegmentWithNegativeLengthAndZeroForceThrowsException()
    {
        Assert.Throws<InvalidRouteSegmentConfigurationException>(() => new RouteSegment(-100));
    }

    [Fact]
    public void StationWithNegativeStopTimeThrowsException()
    {
        Assert.Throws<InvalidStationConfigurationException>(() => new Station(10, -60));
    }

    [Fact]
    public void StationWithNegativeMaxVelocityThrowsException()
    {
        Assert.Throws<InvalidStationConfigurationException>(() => new Station(-10, 60));
    }
}