using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using PurrNet;

public class UnitMovement : NetworkIdentity
    //dont understand why but you need to freeze position on units so they dont turbo run away on spawn
    //turn on trigger on sphereCollider
    //turn on is kinimatic in rigidbody
{
    UnitStats unit;

    [SerializeField] public UnityEngine.AI.NavMeshAgent navMeshAgent;

    [SerializeField] float moveSpeed = 2f;
    public float MoveSpeed
    {
        get { return moveSpeed; }
        set { moveSpeed = Mathf.Max(0, value); }
    }

    public Vector3 currentDestination;
    public bool attackMoving;

    private void Awake()
    {
        unit = GetComponent<UnitStats>();
    }

    private void Start()
    {
        navMeshAgent.speed = moveSpeed;
        navMeshAgent.acceleration = moveSpeed * 5;
    }

    public void MoveUnit(Vector3 destination)
    {
        currentDestination = destination; 

        navMeshAgent.isStopped = false;
        navMeshAgent.SetDestination(destination);
        LookAtDestination(destination);
        unit.State.ChangeState(UnitState.Moving);
    }

    public void AttackMoveUnit(Vector3 destination)
    {
        currentDestination = destination; 

        navMeshAgent.isStopped = false;
        navMeshAgent.SetDestination(destination);
        LookAtDestination(destination);
        unit.State.ChangeState(UnitState.AttackMoving);
    }

    public void StopMovement() 
    {
        navMeshAgent.isStopped = true;
        navMeshAgent.ResetPath();
    }

    public void LookAtDestination(Vector3 destination)
    {
        StartCoroutine(SmoothLookAt(destination, 0.15f)); // 0.1–0.2 seconds
    }

    private IEnumerator SmoothLookAt(Vector3 destination, float duration)
    {
        Vector3 direction = destination - navMeshAgent.transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        Vector3 euler = targetRotation.eulerAngles;
        targetRotation = Quaternion.Euler(0, euler.y, 0);

        Quaternion startRotation = navMeshAgent.transform.rotation;

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float lerp = t / duration;

            navMeshAgent.transform.rotation = Quaternion.Slerp(startRotation, targetRotation, lerp);

            yield return null;
        }

        // Snap exactly to final rotation
        navMeshAgent.transform.rotation = targetRotation;
    }

}
