using WeldingRobot.Core.Controllers;
using Xunit;

namespace WeldingRobot.Tests;

public class PidControllerTests
{
    [Fact]
    public void Update_WhenMeasurementEqualsSetpoint_ReturnsNearZero()
    {
        var pid = new PidController(kp: 1.0, ki: 0.0, kd: 0.0);
        double output = pid.Update(measurement: 5.0, setpoint: 5.0);
        Assert.Equal(0.0, output, precision: 6);
    }

    [Fact]
    public void Update_WhenMeasurementBelowSetpoint_ReturnsPositiveOutput()
    {
        var pid = new PidController(kp: 1.0, ki: 0.0, kd: 0.0);
        double output = pid.Update(measurement: 4.0, setpoint: 5.0);
        Assert.True(output > 0, $"Expected positive output, got {output}");
    }

    [Fact]
    public void Update_WhenMeasurementAboveSetpoint_ReturnsNegativeOutput()
    {
        var pid = new PidController(kp: 1.0, ki: 0.0, kd: 0.0);
        double output = pid.Update(measurement: 6.0, setpoint: 5.0);
        Assert.True(output < 0, $"Expected negative output, got {output}");
    }

    [Fact]
    public void Output_IsClampedToConfiguredLimits()
    {
        var pid = new PidController(kp: 100.0, ki: 0.0, kd: 0.0)
        {
            OutputMin = -5.0,
            OutputMax = 5.0
        };
        double output = pid.Update(measurement: 0.0, setpoint: 100.0);
        Assert.Equal(5.0, output);
    }

    [Fact]
    public void Reset_ClearsIntegralAndDerivativeState()
    {
        var pid = new PidController(kp: 1.0, ki: 1.0, kd: 1.0);
        // Accumulate integral
        pid.Update(measurement: 4.0, setpoint: 5.0, dt: 1.0);
        pid.Update(measurement: 4.0, setpoint: 5.0, dt: 1.0);

        pid.Reset();

        // After reset the first update should behave as if no history exists
        double output = pid.Update(measurement: 4.0, setpoint: 5.0, dt: 1.0);
        // error=1 => Kp*1 + Ki*1*1 + Kd*0 = 2 (derivative is 0 on first update after reset)
        Assert.Equal(2.0, output, precision: 6);
    }
}
