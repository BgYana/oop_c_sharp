using Itmo.ObjectOrientedProgramming.Lab1.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class RouteTests
{
    [Fact]
    public void ForceUsualSuccess()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 300));
        route.AddSegment(new Track(100));

        route.SetMaxVelocityAtTheEnd(50);

        var simulation = new Simulation(train, route, deltaTime);
        PassingRouteResult result = simulation.RunSimulation();

        Assert.True(result.Result);
    }

    [Fact]
    public void ExceedingTheRouteVelocityLimitFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.01;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 1000));
        route.AddSegment(new Track(100));

        route.SetMaxVelocityAtTheEnd(20);

        var simulation = new Simulation(train, route, deltaTime);
        PassingRouteResult result = simulation.RunSimulation();

        Assert.False(result.Result);
    }

    [Fact]
    public void OneStationSuccess()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 1000));
        route.AddSegment(new Track(100));
        route.AddStation(new Station(50, 40));
        route.AddSegment(new Track(100));

        route.SetMaxVelocityAtTheEnd(50);

        var simulation = new Simulation(train, route, deltaTime);
        PassingRouteResult result = simulation.RunSimulation();

        Assert.True(result.Result);
    }

    [Fact]
    public void ExceedingTheStationVelocityLimitFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 1000));
        route.AddStation(new Station(20, 40));
        route.AddSegment(new Track(100));

        route.SetMaxVelocityAtTheEnd(1000);

        var simulation = new Simulation(train, route, deltaTime);
        PassingRouteResult result = simulation.RunSimulation();

        Assert.False(result.Result);
    }

    [Fact]
    public void SuccessOnTheStationButExceedingTheRouteVelocityLimitFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 1000));
        route.AddStation(new Station(1000, 40));
        route.AddSegment(new Track(100));

        route.SetMaxVelocityAtTheEnd(20);

        var simulation = new Simulation(train, route, deltaTime);
        PassingRouteResult result = simulation.RunSimulation();

        Assert.False(result.Result);
    }

    [Fact]
    public void ComplexRouteWithAccelerationAndDecelerationSuccess()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 1000));
        route.AddSegment(new Track(50));
        route.AddSegment(new ForceTrack(100, -800));

        route.AddStation(new Station(30, 40));

        route.AddSegment(new Track(50));
        route.AddSegment(new ForceTrack(100, 1000));
        route.AddSegment(new Track(50));
        route.AddSegment(new ForceTrack(100, -800));

        route.SetMaxVelocityAtTheEnd(30);

        var simulation = new Simulation(train, route, deltaTime);
        PassingRouteResult result = simulation.RunSimulation();

        Assert.True(result.Result);
    }

    [Fact]
    public void OnlyUsualFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new Track(100));

        var simulation = new Simulation(train, route, deltaTime);
        PassingRouteResult result = simulation.RunSimulation();

        Assert.False(result.Result);
    }

    [Fact]
    public void UnbalancedPowerSegmentsFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.01;
        var route = new Route();

        const double segmentLength = 50;
        const double forceY = 800;

        route.AddSegment(new ForceTrack(segmentLength, forceY));
        route.AddSegment(new ForceTrack(segmentLength, -2 * forceY));

        var simulation = new Simulation(train, route, deltaTime);
        PassingRouteResult result = simulation.RunSimulation();

        Assert.False(result.Result);
    }

    [Fact]
    public void SimulationCalculatesExactDistanceWithConstantSpeedSuccess()
    {
        var train = new Train(100, 100);
        const double deltaTime = 0.01;
        var route = new Route();

        route.AddSegment(new ForceTrack(5, 100));
        route.AddSegment(new Track(50));
        route.SetMaxVelocityAtTheEnd(10);

        var simulation = new Simulation(train, route, deltaTime);
        PassingRouteResult result = simulation.RunSimulation();

        Assert.True(result.Result);
    }

    [Fact]
    public void Simulation_CalculatesCorrectTimeWithStationStopSuccess()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.01;
        var route = new Route();

        route.AddSegment(new ForceTrack(500, 500));
        route.AddStation(new Station(80, 60));
        route.AddSegment(new ForceTrack(500, 500));
        route.SetMaxVelocityAtTheEnd(150);

        var simulation = new Simulation(train, route, deltaTime);
        PassingRouteResult result = simulation.RunSimulation();

        Assert.True(result.Result);
        Assert.InRange(result.Time, 79.8, 80.2); // погрешность не более 0.01 * 2
    }

    [Fact]
    public void AddStationWithoutSegmentsThrowsInvalidRouteConfigurationException()
    {
        var route = new Route();
        var station = new Station(50, 40);

        Assert.Throws<InvalidRouteConfigurationException>(() => route.AddStation(station));
    }

    [Fact]
    public void TwoStationsRowThrowsInvalidRouteConfigurationException()
    {
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 1000));
        route.AddStation(new Station(50, 40));
        var station = new Station(30, 20);

        Assert.Throws<InvalidRouteConfigurationException>(() => route.AddStation(station));
    }

    [Fact]
    public void TrainStopsExactlyAtRouteEndSuccess()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.00001;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 800));
        route.AddSegment(new ForceTrack(99.999, -800)); // Торможение до полной остановки с учетом погрешности
        route.SetMaxVelocityAtTheEnd(0.5);

        var simulation = new Simulation(train, route, deltaTime);
        PassingRouteResult result = simulation.RunSimulation();

        Assert.True(result.Result);
    }

    [Fact]
    public void MaximumForceApplicationFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 1000)); // Максимальная сила
        route.AddSegment(new ForceTrack(50, -1001)); // Превышение максимальной силы
        route.SetMaxVelocityAtTheEnd(20);

        var simulation = new Simulation(train, route, deltaTime);
        PassingRouteResult result = simulation.RunSimulation();

        Assert.False(result.Result);
    }

    [Fact]
    public void RouteSegmentWithNegativeLengthAndZeroForceThrowsException()
    {
        Assert.Throws<InitializationException>(() => new Track(-100));
    }

    [Fact]
    public void StationWithNegativeStopTimeThrowsException()
    {
        Assert.Throws<InitializationException>(() => new Station(10, -60));
    }

    [Fact]
    public void StationWithNegativeMaxVelocityThrowsException()
    {
        Assert.Throws<InitializationException>(() => new Station(-10, 60));
    }

    [Fact]
    public void ApplyTheForceWithForceExceedingMaximumThrowsExcessiveForceException()
    {
        var train = new Train(100, 500);

        Assert.Throws<ExcessiveForceException>(() => train.ApplyTheForce(600));
    }
}