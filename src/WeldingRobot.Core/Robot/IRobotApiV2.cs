namespace WeldingRobot.Core.Robot;

/// <summary>Robot API v2 interface — richer contract.</summary>
public interface IRobotApiV2
{
    /// <summary>Returns a snapshot containing distance and metadata.</summary>
    RobotReading ReadSensor();

    /// <summary>Applies a correction vector to the robot actuator.</summary>
    void ApplyCorrection(double correction, string source);

    /// <summary>Returns the current API version string.</summary>
    string Version { get; }
}

public record RobotReading(double Distance, DateTime Timestamp, string SensorId);
