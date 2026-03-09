using WeldingRobot.Core.Sensors;

namespace WeldingRobot.Core.Robot;

/// <summary>Concrete implementation of robot API v2.</summary>
public class RobotApiV2 : IRobotApiV2
{
    private readonly DistanceSensor _sensor;
    private double _lastCorrection;

    public string Version => "v2";

    public RobotApiV2(DistanceSensor sensor)
    {
        _sensor = sensor;
    }

    public RobotReading ReadSensor()
    {
        double distance = _sensor.Read(_lastCorrection);
        return new RobotReading(distance, DateTime.UtcNow, "sensor-01");
    }

    public void ApplyCorrection(double correction, string source)
    {
        _lastCorrection = correction;
    }
}
