using UnityEngine;
using System.Collections.Generic;

public class UnitStateController
{
    private readonly Dictionary<UnitState, IUnitState> states;
    private IUnitState currentState;
    public UnitState CurrentState { get; private set; } = UnitState.None;

    public UnitStateController(Dictionary<UnitState, IUnitState> statesDict)
    {
        states = statesDict;
    }

    public void ChangeState(UnitState newState)
    {
        if (newState == CurrentState && currentState != null)
            return;

        currentState?.Exit();
        CurrentState = newState;
        currentState = states[newState];
        currentState.Enter();
    }

    public void Tick(float dt)
    {
        currentState?.Tick(dt);
    }
}
