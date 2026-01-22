using UnityEngine;
using UnityEngine.AI;

public class AttackingState : IUnitState
{
    private readonly UnitStats unit;
    private readonly UnitAttackSystem attack;
    private readonly NavMeshAgent agent;

    private float attackCooldown;
    private float animDelayTimer;

    private float targetLossTimer = 0f;
    private const float TargetLossGracePeriod = 0.15f; // 100 - 150 ms feels right

    public AttackingState(UnitStats unit)
    {
        this.unit = unit;
        this.attack = unit.AttackSystem;
        this.agent = unit.Movement.navMeshAgent;
    }
    public void Enter()
    {
        attackCooldown = 0f;
        animDelayTimer = 0f;
        unit.AttackSystem.SyncTarget(unit.AttackSystem.targetToAttack);

        unit.AttackSystem.SetAttackMaterial();
    }
    public void Tick(float dt)
    {
        var target = attack.targetToAttack;

        //No target - return to idle
        if (target == null)
        {
            targetLossTimer += dt;

            //Give the AttackSystem time to pick a new target
            if (targetLossTimer < TargetLossGracePeriod)
                return;

            //Grace period expired — now transition out
            if (unit.Movement.attackMoving)
            {
                //unit.AttackSystem.PickClosestTarget();
                //if (unit.AttackSystem.targetToAttack == null)
                unit.Movement.AttackMoveUnit(unit.Movement.currentDestination);
            }
            else
            {
                unit.Movement.StopMovement();
                unit.State.ChangeState(UnitState.Idle);
            }

            return;
        }
        else
        {
            //Reset timer when we have a target again
            targetLossTimer = 0f;
        }

        float dist = Vector3.Distance(unit.transform.position, target.transform.position);

        //If out of attack range - chase
        if (dist > attack.AttackRange)
        {
            agent.isStopped = false;
            agent.SetDestination(target.transform.position);
            return;
        }

        //In range - stop moving
        unit.Movement.StopMovement();

        //Rotate toward target (optional)
        unit.Movement.LookAtDestination(attack.targetToAttack.transform.position);

        //Attack timing
        attackCooldown -= dt;

        if (attackCooldown <= 0f)
        {
            //Start attack animation delay
            animDelayTimer = attack.AttackAnimDelay;
            attackCooldown = 1f / attack.AttackRate;
        }

        //Wait for animation delay before applying damage
        if (animDelayTimer > 0f)
        {
            animDelayTimer -= dt;
            if (animDelayTimer <= 0f)
            {
                attack.AttackUnit(target);
            }
        }
    }

    public void Exit()
    {

    }
}
