using UnityEngine;

public class MovingState : IUnitState
{
    private readonly UnitStats unit;

    public MovingState(UnitStats newUnit)
    {
        this.unit = newUnit;
    }

    public void Enter()
    {
        unit.AttackSystem.SetNewTarget(null);
        unit.AttackSystem.SetMovingMaterial();
    }
    public void Tick(float dt)
    {
        var agent = unit.Movement.navMeshAgent;

        // More reliable arrival check
        if (!agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance &&
            (!agent.hasPath || agent.velocity.sqrMagnitude == 0f))
        {
            unit.State.ChangeState(UnitState.Idle);
        }
    }
    public void Exit()
    {

    }
}
