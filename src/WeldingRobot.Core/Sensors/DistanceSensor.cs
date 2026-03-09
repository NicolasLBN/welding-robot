namespace WeldingRobot.Core.Sensors;

/// <summary>
/// Virtual distance sensor that simulates noisy distance measurements.
/// The true distance drifts around the target; Gaussian noise is added.
/// </summary>
public class DistanceSensor
{
    private readonly Random _random;
    private double _trueDistance;

    public double TargetDistance { get; } = 5.0; // mm

    public DistanceSensor(int seed = 42)
    {
        _random = new Random(seed);
        _trueDistance = TargetDistance;
    }

    /// <summary>
    /// Applies a PID correction to the true distance and returns a noisy reading.
    /// </summary>
    /// <param name="pidCorrection">The correction value produced by the PID controller (mm).</param>
    public double Read(double pidCorrection = 0.0)
    {
        // Move true distance based on PID correction (damped)
        _trueDistance -= pidCorrection * 0.1;

        // Add a small random drift
        _trueDistance += (_random.NextDouble() - 0.5) * 0.4;

        // Clamp to realistic range
        _trueDistance = Math.Clamp(_trueDistance, 0.5, 15.0);

        // Add Gaussian noise (Box-Muller)
        double noise = GaussianNoise(0, 0.15);

        return _trueDistance + noise;
    }

    /// <summary>Returns current true distance (without noise) for diagnostics.</summary>
    public double TrueDistance => _trueDistance;

    private double GaussianNoise(double mean, double stdDev)
    {
        double u1 = 1.0 - _random.NextDouble();
        double u2 = 1.0 - _random.NextDouble();
        double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
        return mean + stdDev * randStdNormal;
    }
}
