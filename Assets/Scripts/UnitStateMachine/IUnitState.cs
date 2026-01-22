using UnityEngine;

public enum UnitState
{
    None,
    Idle,
    Moving,
    AttackMoving,
    Attacking,
    Following,
    Casting,
    Dead,
    Disabled
}


public interface IUnitState
{
    void Enter();
    void Tick(float dt);
    void Exit();
}
