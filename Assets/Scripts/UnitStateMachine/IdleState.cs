using UnityEngine;

public class IdleState : IUnitState
{
    private readonly UnitStats unit;

    public IdleState(UnitStats newUnit) 
    { 
        this.unit = newUnit;
    }
    public void Enter()
    {
        unit.Movement.StopMovement();
        unit.AttackSystem.SetIdleMaterial();

        if (unit.AttackSystem.targetToAttack == null)
        {
            unit.AttackSystem.PickClosestTarget();
        }
    }
    public void Tick(float dt)
    {
        if (!unit.isOwner)
            return;

        if (unit.AttackSystem.targetToAttack != null)
            unit.State.ChangeState(UnitState.Attacking);
    }
    public void Exit() { }
}

