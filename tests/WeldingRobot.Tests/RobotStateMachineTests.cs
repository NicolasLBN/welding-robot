using WeldingRobot.Core.Models;
using WeldingRobot.Core.StateMachine;
using Xunit;

namespace WeldingRobot.Tests;

public class RobotStateMachineTests
{
    [Fact]
    public void InitialState_IsIdle()
    {
        var sm = new RobotStateMachine();
        Assert.Equal(RobotState.Idle, sm.CurrentState);
    }

    [Fact]
    public void Idle_CanTransitionTo_Ready()
    {
        var sm = new RobotStateMachine();
        bool result = sm.TryTransition(RobotState.Ready);
        Assert.True(result);
        Assert.Equal(RobotState.Ready, sm.CurrentState);
    }

    [Fact]
    public void Idle_CannotTransitionTo_Welding()
    {
        var sm = new RobotStateMachine();
        bool result = sm.TryTransition(RobotState.Welding);
        Assert.False(result);
        Assert.Equal(RobotState.Idle, sm.CurrentState);
    }

    [Fact]
    public void Ready_CanTransitionTo_Welding()
    {
        var sm = new RobotStateMachine();
        sm.TryTransition(RobotState.Ready);
        bool result = sm.TryTransition(RobotState.Welding);
        Assert.True(result);
        Assert.Equal(RobotState.Welding, sm.CurrentState);
    }

    [Fact]
    public void Welding_CanTransitionTo_Error()
    {
        var sm = new RobotStateMachine();
        sm.TryTransition(RobotState.Ready);
        sm.TryTransition(RobotState.Welding);
        bool result = sm.TryTransition(RobotState.Error);
        Assert.True(result);
        Assert.Equal(RobotState.Error, sm.CurrentState);
    }

    [Fact]
    public void Error_CanTransitionTo_Recovery()
    {
        var sm = new RobotStateMachine();
        sm.TryTransition(RobotState.Ready);
        sm.TryTransition(RobotState.Welding);
        sm.TryTransition(RobotState.Error);
        bool result = sm.TryTransition(RobotState.Recovery);
        Assert.True(result);
        Assert.Equal(RobotState.Recovery, sm.CurrentState);
    }

    [Fact]
    public void Recovery_CanTransitionTo_Idle()
    {
        var sm = new RobotStateMachine();
        sm.TryTransition(RobotState.Ready);
        sm.TryTransition(RobotState.Welding);
        sm.TryTransition(RobotState.Error);
        sm.TryTransition(RobotState.Recovery);
        bool result = sm.TryTransition(RobotState.Idle);
        Assert.True(result);
        Assert.Equal(RobotState.Idle, sm.CurrentState);
    }

    [Fact]
    public void StateChanged_EventFires_OnValidTransition()
    {
        var sm = new RobotStateMachine();
        RobotState? fromState = null;
        RobotState? toState = null;

        sm.StateChanged += (from, to) => { fromState = from; toState = to; };
        sm.TryTransition(RobotState.Ready);

        Assert.Equal(RobotState.Idle, fromState);
        Assert.Equal(RobotState.Ready, toState);
    }

    [Fact]
    public void StateChanged_EventDoesNotFire_OnInvalidTransition()
    {
        var sm = new RobotStateMachine();
        bool fired = false;
        sm.StateChanged += (_, _) => fired = true;
        sm.TryTransition(RobotState.Welding); // not allowed from Idle
        Assert.False(fired);
    }
}
