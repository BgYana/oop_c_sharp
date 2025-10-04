using Itmo.ObjectOrientedProgramming.Lab1.Exceptions;
using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;
using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments.RouteValues;
using Itmo.ObjectOrientedProgramming.Lab1.Values;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class RouteTests
{
    [Fact]
    public void ForceUsualSuccess()
    {
        // Arrange
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var segments = new List<IRouteSegment>
        {
            new ForceTrack(new TrackLength(100), 300),
            new Track(new TrackLength(100)),
        };
        var route = new Route(segments, new MaxAllowedVelocity(50));

        // Act
        RouteResult result = route.RunSimulation(train, new DeltaTime(deltaTime));

        // Assert
        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public void ExceedingTheRouteVelocityLimitFailure()
    {
        // Arrange
        var train = new Train(100, 1000);
        const double deltaTime = 0.01;
        var segments = new List<IRouteSegment>
        {
            new ForceTrack(new TrackLength(100), 1000),
            new Track(new TrackLength(100)),
        };
        var route = new Route(segments, new MaxAllowedVelocity(20));

        // Act
        RouteResult result = route.RunSimulation(train, new DeltaTime(deltaTime));

        // Assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void OneStationSuccess()
    {
        // Arrange
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var segments = new List<IRouteSegment>
        {
            new ForceTrack(new TrackLength(100), 1000),
            new Track(new TrackLength(100)),
            new Station(new MaxAllowedVelocity(50), new StopTime(40)),
            new Track(new TrackLength(100)),
        };
        var route = new Route(segments, new MaxAllowedVelocity(50));

        // Act
        RouteResult result = route.RunSimulation(train, new DeltaTime(deltaTime));

        // Assert
        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public void ExceedingTheStationVelocityLimitFailure()
    {
        // Arrange
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var segments = new List<IRouteSegment>
        {
            new ForceTrack(new TrackLength(100), 1000),
            new Station(new MaxAllowedVelocity(20), new StopTime(40)),
            new Track(new TrackLength(100)),
        };
        var route = new Route(segments, new MaxAllowedVelocity(1000));

        // Act
        RouteResult result = route.RunSimulation(train, new DeltaTime(deltaTime));

        // Assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void SuccessOnTheStationButExceedingTheRouteVelocityLimitFailure()
    {
        // Arrange
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var segments = new List<IRouteSegment>
        {
            new ForceTrack(new TrackLength(100), 1000),
            new Station(new MaxAllowedVelocity(1000), new StopTime(40)),
            new Track(new TrackLength(100)),
        };
        var route = new Route(segments, new MaxAllowedVelocity(20));

        // Act
        RouteResult result = route.RunSimulation(train, new DeltaTime(deltaTime));

        // Assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void ComplexRouteWithAccelerationAndDecelerationSuccess()
    {
        // Arrange
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var segments = new List<IRouteSegment>
        {
            new ForceTrack(new TrackLength(100), 1000),
            new Track(new TrackLength(50)),
            new ForceTrack(new TrackLength(100), -800),
            new Station(new MaxAllowedVelocity(30), new StopTime(40)),
            new Track(new TrackLength(50)),
            new ForceTrack(new TrackLength(100), 1000),
            new Track(new TrackLength(50)),
            new ForceTrack(new TrackLength(100), -800),
        };
        var route = new Route(segments, new MaxAllowedVelocity(30));

        // Act
        RouteResult result = route.RunSimulation(train, new DeltaTime(deltaTime));

        // Assert
        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public void OnlyUsualFailure()
    {
        // Arrange
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var segments = new List<IRouteSegment>
        {
            new Track(new TrackLength(100)),
        };
        var route = new Route(segments, new MaxAllowedVelocity(1000));

        // Act
        RouteResult result = route.RunSimulation(train, new DeltaTime(deltaTime));

        // Assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void UnbalancedPowerSegmentsFailure()
    {
        // Arrange
        var train = new Train(100, 1000);
        const double deltaTime = 0.01;
        const double segmentLength = 50;
        const double forceY = 800;
        var segments = new List<IRouteSegment>
        {
            new ForceTrack(new TrackLength(segmentLength), forceY),
            new ForceTrack(new TrackLength(segmentLength), -2 * forceY),
        };
        var route = new Route(segments, new MaxAllowedVelocity(1000));

        // Act
        RouteResult result = route.RunSimulation(train, new DeltaTime(deltaTime));

        // Assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void SimulationCalculatesExactDistanceWithConstantSpeedSuccess()
    {
        // Arrange
        var train = new Train(100, 100);
        const double deltaTime = 0.01;
        var segments = new List<IRouteSegment>
        {
            new ForceTrack(new TrackLength(5), 100),
            new Track(new TrackLength(50)),
        };
        var route = new Route(segments, new MaxAllowedVelocity(10));

        // Act
        RouteResult result = route.RunSimulation(train, new DeltaTime(deltaTime));

        // Assert
        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public void Simulation_CalculatesCorrectTimeWithStationStopSuccess()
    {
        // Arrange
        var train = new Train(100, 1000);
        const double deltaTime = 0.01;
        var segments = new List<IRouteSegment>
        {
            new ForceTrack(new TrackLength(500), 500),
            new Station(new MaxAllowedVelocity(80), new StopTime(60)),
            new ForceTrack(new TrackLength(500), 500),
        };
        var route = new Route(segments, new MaxAllowedVelocity(150));

        // Act
        RouteResult result = route.RunSimulation(train, new DeltaTime(deltaTime));

        // Assert
        Assert.IsType<RouteResult.Success>(result);

        if (result is RouteResult.Success success)
        {
            Assert.InRange(success.Time, 79.8, 80.2); // погрешность не более 0.01 * 2
        }
    }

    [Fact]
    public void TrainStopsExactlyAtRouteEndSuccess()
    {
        // Arrange
        var train = new Train(100, 1000);
        const double deltaTime = 0.00001;
        var segments = new List<IRouteSegment>
        {
            new ForceTrack(new TrackLength(100), 800),
            new ForceTrack(new TrackLength(99.999), -800), // Торможение до полной остановки с учетом погрешности
        };
        var route = new Route(segments, new MaxAllowedVelocity(0.5));

        // Act
        RouteResult result = route.RunSimulation(train, new DeltaTime(deltaTime));

        // Assert
        Assert.IsType<RouteResult.Success>(result);
    }

    [Fact]
    public void MaximumForceApplicationFailure()
    {
        // Arrange
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var segments = new List<IRouteSegment>
        {
            new ForceTrack(new TrackLength(100), 1000), // Максимальная сила
            new ForceTrack(new TrackLength(50), -1001), // Превышение максимальной силы
        };
        var route = new Route(segments, new MaxAllowedVelocity(20));

        // Act
        RouteResult result = route.RunSimulation(train, new DeltaTime(deltaTime));

        // Assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void StationAsFirstSegmentReturnsFailure()
    {
        // Arrange
        var train = new Train(100, 1000);
        const double deltaTime = 0.1;
        var segments = new List<IRouteSegment>
        {
            new Station(new MaxAllowedVelocity(50), new StopTime(40)),
            new Track(new TrackLength(100)),
        };
        var route = new Route(segments, new MaxAllowedVelocity(1000));

        // Act
        RouteResult result = route.RunSimulation(train, new DeltaTime(deltaTime));

        // Assert
        Assert.IsType<RouteResult.Failure>(result);
    }

    [Fact]
    public void RouteSegmentWithNegativeLengthAndZeroForceThrowsException()
    {
        // Arrange & Act & Assert
        Assert.Throws<InitializationException>(() => new Track(new TrackLength(-100)));
    }

    [Fact]
    public void StationWithNegativeStopTimeThrowsException()
    {
        // Arrange & Act & Assert
        Assert.Throws<InitializationException>(() => new Station(new MaxAllowedVelocity(10), new StopTime(-60)));
    }

    [Fact]
    public void StationWithNegativeMaxVelocityThrowsException()
    {
        // Arrange & Act & Assert
        Assert.Throws<InitializationException>(() => new Station(new MaxAllowedVelocity(-10), new StopTime(60)));
    }

    [Fact]
    public void ApplyTheForceWithForceExceedingMaximumThrowsExcessiveForceException()
    {
        // Arrange
        var train = new Train(100, 500);

        // Act & Assert
        Assert.Throws<ExcessiveForceException>(() => train.ApplyTheForce(600));
    }
}