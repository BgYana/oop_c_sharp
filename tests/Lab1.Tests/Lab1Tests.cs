using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class Lab1Tests
{
    [Fact]
    public void ForceUsualSuccess()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 300, deltaTime));
        route.AddSegment(new Track(100, deltaTime));

        route.SetMaxVelocityAtTheEnd(50);

        var simulation = new Simulation(train, route);
        double? result = simulation.RunSimulation();

        Assert.True(result.HasValue);
    }

    [Fact]
    public void ExceedingTheRouteVelocityLimitFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 1000, deltaTime));
        route.AddSegment(new Track(100, deltaTime));

        route.SetMaxVelocityAtTheEnd(20);

        var simulation = new Simulation(train, route);
        double? result = simulation.RunSimulation();

        Assert.True(result.HasValue);
    }

    [Fact]
    public void OneStationSuccess()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 1000, deltaTime));
        route.AddSegment(new Track(100, deltaTime));
        route.AddStation(new Station(50, 40));
        route.AddSegment(new Track(100, deltaTime));

        route.SetMaxVelocityAtTheEnd(50);

        var simulation = new Simulation(train, route);
        double? result = simulation.RunSimulation();

        Assert.True(result.HasValue);
    }

    [Fact]
    public void ExceedingTheStationVelocityLimitFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 1000, deltaTime));
        route.AddStation(new Station(20, 40));
        route.AddSegment(new Track(100, deltaTime));

        route.SetMaxVelocityAtTheEnd(1000);

        var simulation = new Simulation(train, route);
        double? result = simulation.RunSimulation();

        Assert.True(result is null);
    }

    [Fact]
    public void SuccessOnTheStationButExceedingTheRouteVelocityLimitFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 1000, deltaTime));
        route.AddStation(new Station(1000, 40));
        route.AddSegment(new Track(100, deltaTime));

        route.SetMaxVelocityAtTheEnd(20);

        var simulation = new Simulation(train, route);
        double? result = simulation.RunSimulation();

        Assert.True(result.HasValue);
    }

    [Fact]
    public void ComplexRouteWithAccelerationAndDecelerationSuccess()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 1000, deltaTime));
        route.AddSegment(new Track(50, deltaTime));
        route.AddSegment(new ForceTrack(100, -800, deltaTime));

        route.AddStation(new Station(30, 40));

        route.AddSegment(new Track(50, deltaTime));
        route.AddSegment(new ForceTrack(100, 1000, deltaTime));
        route.AddSegment(new Track(50,  deltaTime));
        route.AddSegment(new ForceTrack(100, -800,  deltaTime));

        route.SetMaxVelocityAtTheEnd(30);

        var simulation = new Simulation(train, route);
        double? result = simulation.RunSimulation();

        Assert.True(result.HasValue);
    }

    [Fact]
    public void OnlyUsualFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new Track(100,  deltaTime));

        var simulation = new Simulation(train, route);
        double? result = simulation.RunSimulation();

        Assert.True(result is null);
    }

    [Fact]
    public void UnbalancedPowerSegmentsFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.01;
        var route = new Route();

        const double segmentLength = 50;
        const double forceY = 800;

        route.AddSegment(new ForceTrack(segmentLength, forceY, deltaTime));
        route.AddSegment(new ForceTrack(segmentLength, -2 * forceY, deltaTime));

        var simulation = new Simulation(train, route);
        double? result = simulation.RunSimulation();

        Assert.True(result is null);
    }

    [Fact]
    public void SimulationCalculatesExactDistanceWithConstantSpeedSuccess()
    {
        var train = new Train(100, 100);
        const double deltaTime = 0.01;
        var route = new Route();

        route.AddSegment(new ForceTrack(5, 100, deltaTime));
        route.AddSegment(new Track(50, deltaTime));
        route.SetMaxVelocityAtTheEnd(10);

        var simulation = new Simulation(train, route);
        double? result = simulation.RunSimulation();

        Assert.True(result.HasValue);
    }

    [Fact]
    public void Simulation_CalculatesCorrectTimeWithStationStopSuccess()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.01;
        var route = new Route();

        route.AddSegment(new ForceTrack(500, 500, deltaTime));
        route.AddStation(new Station(80, 60));
        route.AddSegment(new ForceTrack(500, 500, deltaTime));
        route.SetMaxVelocityAtTheEnd(150);

        var simulation = new Simulation(train, route);
        double? result = simulation.RunSimulation();

        Assert.True(result.HasValue);
        Assert.InRange(result.Value, 79.8, 80.2); // погрешность не более 0.01 * 2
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
        const double deltaTime = 0.1;

        route.AddSegment(new ForceTrack(100, 1000, deltaTime));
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

        route.AddSegment(new ForceTrack(100, 800, deltaTime));
        route.AddSegment(new ForceTrack(99.999, -800, deltaTime)); // Торможение до полной остановки с учетом погрешности
        route.SetMaxVelocityAtTheEnd(0.5);

        var simulation = new Simulation(train, route);
        double? result = simulation.RunSimulation();

        Assert.True(result.HasValue);
    }

    [Fact]
    public void MaximumForceApplicationFailure()
    {
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var route = new Route();

        route.AddSegment(new ForceTrack(100, 1000, deltaTime)); // Максимальная сила
        route.AddSegment(new ForceTrack(50, -1001, deltaTime)); // Превышение максимальной силы
        route.SetMaxVelocityAtTheEnd(20);

        var simulation = new Simulation(train, route);
        double? result = simulation.RunSimulation();

        Assert.True(result is null);
    }

    [Fact]
    public void RouteSegmentWithNegativeLengthAndZeroForceThrowsException()
    {
        const double deltaTime = 0.1;
        Assert.Throws<InvalidRouteSegmentConfigurationException>(() => new Track(-100, deltaTime));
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