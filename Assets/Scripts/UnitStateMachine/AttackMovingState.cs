using UnityEngine;

public class AttackMovingState : IUnitState
{
    private readonly UnitStats unit;

    public AttackMovingState(UnitStats newUnit)
    {
        this.unit = newUnit;
    }

    public void Enter()
    {
        unit.Movement.attackMoving = true;
        unit.AttackSystem.SetAttackMovingMaterial();
        unit.AttackSystem.PickClosestTarget();
        if (unit.AttackSystem.targetToAttack)
        {
            unit.State.ChangeState(UnitState.Attacking);
            return;
        }
    }

    public void Tick(float dt)
    {
        if (unit.AttackSystem.targetToAttack)
        {
            unit.State.ChangeState(UnitState.Attacking);
            return;
        }

        var agent = unit.Movement.navMeshAgent;

        if (!agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance &&
            (!agent.hasPath || agent.velocity.sqrMagnitude == 0f))
        {
            unit.Movement.attackMoving = false;
            unit.State.ChangeState(UnitState.Idle);
        }
    }
    public void Exit()
    {

    }
}