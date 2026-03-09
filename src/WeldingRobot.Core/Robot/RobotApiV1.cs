using WeldingRobot.Core.Sensors;

namespace WeldingRobot.Core.Robot;

/// <summary>Concrete implementation of robot API v1.</summary>
public class RobotApiV1 : IRobotApiV1
{
    private readonly DistanceSensor _sensor;
    private double _lastCorrection;

    public RobotApiV1(DistanceSensor sensor)
    {
        _sensor = sensor;
    }

    public double GetDistance() => _sensor.Read(_lastCorrection);

    public void SetCorrection(double correction) => _lastCorrection = correction;

    public string GetStatus() => "v1:ok";
}
