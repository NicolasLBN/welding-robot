using WeldingRobot.Core.Sensors;
using Xunit;

namespace WeldingRobot.Tests;

public class DistanceSensorTests
{
    [Fact]
    public void Read_ReturnsValueWithinRealisticRange()
    {
        var sensor = new DistanceSensor(seed: 1);
        for (int i = 0; i < 50; i++)
        {
            double reading = sensor.Read();
            Assert.InRange(reading, 0.0, 20.0);
        }
    }

    [Fact]
    public void TargetDistance_IsFiveMm()
    {
        var sensor = new DistanceSensor();
        Assert.Equal(5.0, sensor.TargetDistance);
    }

    [Fact]
    public void Read_WithDifferentSeeds_ProducesDifferentResults()
    {
        var s1 = new DistanceSensor(seed: 1);
        var s2 = new DistanceSensor(seed: 99);
        Assert.NotEqual(s1.Read(), s2.Read());
    }

    [Fact]
    public void TrueDistance_StartsAtTarget()
    {
        var sensor = new DistanceSensor(seed: 0);
        // Before any reads, true distance should be at target
        Assert.Equal(5.0, sensor.TrueDistance);
    }
}
