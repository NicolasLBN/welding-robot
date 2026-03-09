using WeldingRobot.Core.Robot;
using WeldingRobot.Core.Sensors;
using Xunit;

namespace WeldingRobot.Tests;

public class RobotApiAdapterTests
{
    [Fact]
    public void Adapter_Version_IndicatesAdaptedV1()
    {
        var sensor = new DistanceSensor(seed: 1);
        var v1 = new RobotApiV1(sensor);
        IRobotApiV2 adapter = new RobotApiV1ToV2Adapter(v1);

        Assert.Equal("v1-via-adapter", adapter.Version);
    }

    [Fact]
    public void Adapter_ReadSensor_ReturnsValidReading()
    {
        var sensor = new DistanceSensor(seed: 2);
        var v1 = new RobotApiV1(sensor);
        IRobotApiV2 adapter = new RobotApiV1ToV2Adapter(v1);

        var reading = adapter.ReadSensor();

        Assert.InRange(reading.Distance, 0.0, 20.0);
        Assert.Equal("sensor-v1-adapted", reading.SensorId);
        Assert.True(reading.Timestamp <= DateTime.UtcNow);
    }

    [Fact]
    public void Adapter_ApplyCorrection_DoesNotThrow()
    {
        var sensor = new DistanceSensor(seed: 3);
        var v1 = new RobotApiV1(sensor);
        IRobotApiV2 adapter = new RobotApiV1ToV2Adapter(v1);

        var exception = Record.Exception(() => adapter.ApplyCorrection(1.5, "pid"));
        Assert.Null(exception);
    }

    [Fact]
    public void V2Api_Version_IsV2()
    {
        var sensor = new DistanceSensor(seed: 4);
        IRobotApiV2 v2 = new RobotApiV2(sensor);
        Assert.Equal("v2", v2.Version);
    }

    [Fact]
    public void V2Api_ReadSensor_ReturnsValidReading()
    {
        var sensor = new DistanceSensor(seed: 5);
        IRobotApiV2 v2 = new RobotApiV2(sensor);

        var reading = v2.ReadSensor();

        Assert.InRange(reading.Distance, 0.0, 20.0);
        Assert.Equal("sensor-01", reading.SensorId);
    }
}
