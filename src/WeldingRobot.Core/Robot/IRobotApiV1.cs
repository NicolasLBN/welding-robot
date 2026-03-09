namespace WeldingRobot.Core.Robot;

/// <summary>Robot API v1 interface.</summary>
public interface IRobotApiV1
{
    double GetDistance();
    void SetCorrection(double correction);
    string GetStatus();
}
