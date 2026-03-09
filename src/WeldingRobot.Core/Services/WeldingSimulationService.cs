using WeldingRobot.Core.Controllers;
using WeldingRobot.Core.Models;
using WeldingRobot.Core.Robot;
using WeldingRobot.Core.Sensors;
using WeldingRobot.Core.StateMachine;

namespace WeldingRobot.Core.Services;

/// <summary>
/// Orchestrates the welding simulation: sensor reads, PID computation, state transitions,
/// and snapshot publication. Runs a background timer at 200 ms intervals.
/// </summary>
public class WeldingSimulationService : IDisposable
{
    private readonly RobotStateMachine _stateMachine = new();
    private readonly DistanceSensor _sensor = new();
    private readonly PidController _pid = new();
    private IRobotApiV2 _robotApi;

    private Timer? _timer;
    private const double TargetDistance = 5.0;
    private const double ErrorThreshold = 3.0;   // mm — triggers Error state

    // Ring buffer – keep last 120 snapshots (~24 s at 200 ms)
    private readonly Queue<SimulationSnapshot> _history = new();
    private const int HistoryCapacity = 120;

    public IReadOnlyCollection<SimulationSnapshot> History => _history;
    public RobotState CurrentState => _stateMachine.CurrentState;
    public string ApiVersion => _robotApi.Version;
    public bool UsingV1Adapter { get; private set; }

    public event Action? DataUpdated;

    public WeldingSimulationService()
    {
        _robotApi = new RobotApiV2(_sensor);
    }

    // ── State control ────────────────────────────────────────────────────────

    public bool Start()
    {
        if (_stateMachine.CurrentState == RobotState.Idle &&
            _stateMachine.TryTransition(RobotState.Ready) &&
            _stateMachine.TryTransition(RobotState.Welding))
        {
            _pid.Reset();
            _timer = new Timer(Tick, null, TimeSpan.Zero, TimeSpan.FromMilliseconds(200));
            return true;
        }
        return false;
    }

    public bool Stop()
    {
        _timer?.Dispose();
        _timer = null;
        return _stateMachine.TryTransition(RobotState.Idle);
    }

    public bool Recover()
    {
        if (_stateMachine.CurrentState == RobotState.Error &&
            _stateMachine.TryTransition(RobotState.Recovery) &&
            _stateMachine.TryTransition(RobotState.Idle))
        {
            _pid.Reset();
            return true;
        }
        return false;
    }

    /// <summary>
    /// Switches between the native v2 API and the v1-via-adapter.
    /// Only allowed when the robot is Idle.
    /// </summary>
    public bool SwitchApiVersion(bool useV1Adapter)
    {
        if (_stateMachine.CurrentState != RobotState.Idle)
            return false;

        UsingV1Adapter = useV1Adapter;
        _robotApi = useV1Adapter
            ? new RobotApiV1ToV2Adapter(new RobotApiV1(_sensor))
            : new RobotApiV2(_sensor);
        return true;
    }

    // ── Simulation tick ──────────────────────────────────────────────────────

    private void Tick(object? _)
    {
        if (_stateMachine.CurrentState != RobotState.Welding)
            return;

        var reading = _robotApi.ReadSensor();
        double pidOutput = _pid.Update(reading.Distance, TargetDistance);
        _robotApi.ApplyCorrection(pidOutput, "pid");

        double error = Math.Abs(reading.Distance - TargetDistance);

        if (error > ErrorThreshold)
        {
            _stateMachine.TryTransition(RobotState.Error);
            _timer?.Dispose();
            _timer = null;
        }

        var snapshot = new SimulationSnapshot
        {
            Timestamp = reading.Timestamp,
            MeasuredDistance = reading.Distance,
            TargetDistance = TargetDistance,
            PidOutput = pidOutput,
            State = _stateMachine.CurrentState,
            ApiVersion = _robotApi.Version
        };

        lock (_history)
        {
            _history.Enqueue(snapshot);
            if (_history.Count > HistoryCapacity)
                _history.Dequeue();
        }

        DataUpdated?.Invoke();
    }

    public List<SimulationSnapshot> GetHistoryCopy()
    {
        lock (_history)
            return [.. _history];
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }
}
