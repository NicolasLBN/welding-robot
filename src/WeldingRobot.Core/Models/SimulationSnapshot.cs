namespace WeldingRobot.Core.Models;

public class SimulationSnapshot
{
    public DateTime Timestamp { get; init; }
    public double MeasuredDistance { get; init; }
    public double TargetDistance { get; init; }
    public double PidOutput { get; init; }
    public RobotState State { get; init; }
    public string ApiVersion { get; init; } = "v1";
}
