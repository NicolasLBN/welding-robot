namespace WeldingRobot.Core.Controllers;

/// <summary>
/// Discrete PID controller for distance correction.
/// </summary>
public class PidController
{
    public double Kp { get; set; }
    public double Ki { get; set; }
    public double Kd { get; set; }

    private double _integral;
    private double _previousError;
    private bool _firstUpdate = true;

    public double OutputMin { get; set; } = -10.0;
    public double OutputMax { get; set; } = 10.0;

    public PidController(double kp = 1.2, double ki = 0.05, double kd = 0.3)
    {
        Kp = kp;
        Ki = ki;
        Kd = kd;
    }

    /// <summary>
    /// Computes the PID output given the current measurement and target (setpoint).
    /// </summary>
    public double Update(double measurement, double setpoint, double dt = 0.1)
    {
        double error = setpoint - measurement;

        _integral += error * dt;

        double derivative = _firstUpdate ? 0 : (error - _previousError) / dt;
        _firstUpdate = false;
        _previousError = error;

        double output = Kp * error + Ki * _integral + Kd * derivative;

        return Math.Clamp(output, OutputMin, OutputMax);
    }

    public void Reset()
    {
        _integral = 0;
        _previousError = 0;
        _firstUpdate = true;
    }
}
