namespace WeldingRobot.Core.Robot;

/// <summary>
/// Adapter that wraps an <see cref="IRobotApiV1"/> instance and exposes it
/// as an <see cref="IRobotApiV2"/>, bridging legacy v1 robots to the v2 contract.
/// </summary>
public class RobotApiV1ToV2Adapter : IRobotApiV2
{
    private readonly IRobotApiV1 _v1Api;

    public string Version => "v1-via-adapter";

    public RobotApiV1ToV2Adapter(IRobotApiV1 v1Api)
    {
        _v1Api = v1Api;
    }

    public RobotReading ReadSensor()
    {
        double distance = _v1Api.GetDistance();
        return new RobotReading(distance, DateTime.UtcNow, "sensor-v1-adapted");
    }

    public void ApplyCorrection(double correction, string source)
    {
        _v1Api.SetCorrection(correction);
    }
}
