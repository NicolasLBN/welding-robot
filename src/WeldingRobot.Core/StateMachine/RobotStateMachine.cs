using WeldingRobot.Core.Models;

namespace WeldingRobot.Core.StateMachine;

/// <summary>
/// State machine for the welding robot.
/// Allowed transitions:
///   Idle      -> Ready
///   Ready     -> Welding | Idle
///   Welding   -> Idle | Error
///   Error     -> Recovery
///   Recovery  -> Idle | Error
/// </summary>
public class RobotStateMachine
{
    private RobotState _state = RobotState.Idle;

    public RobotState CurrentState => _state;

    public event Action<RobotState, RobotState>? StateChanged;

    private static readonly Dictionary<RobotState, HashSet<RobotState>> AllowedTransitions = new()
    {
        [RobotState.Idle]     = [RobotState.Ready],
        [RobotState.Ready]    = [RobotState.Welding, RobotState.Idle],
        [RobotState.Welding]  = [RobotState.Idle, RobotState.Error],
        [RobotState.Error]    = [RobotState.Recovery],
        [RobotState.Recovery] = [RobotState.Idle, RobotState.Error],
    };

    public bool TryTransition(RobotState target)
    {
        if (!AllowedTransitions.TryGetValue(_state, out var allowed) || !allowed.Contains(target))
            return false;

        var previous = _state;
        _state = target;
        StateChanged?.Invoke(previous, target);
        return true;
    }

    public void ForceTransition(RobotState target)
    {
        var previous = _state;
        _state = target;
        StateChanged?.Invoke(previous, target);
    }
}
