using PurrNet;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitAttackSystem : AttackSystem
{
    [SerializeField] private ParticleSystem attackParticle;

    public GameObject targetToAttack;
    private UnitHealthSystem currentTargetHealth;

    public bool inAttackAnimation;

    private SphereCollider detectionCollider;

    private readonly List<UnitStats> enemiesInRange = new();

    //for debugging
    public Material idleStateMaterial;
    public Material followStateMaterial;
    public Material attackStateMaterial;
    public Material movingStateMaterial;
    public Material attackMovingStateMaterial;

    //stats
    [SerializeField] AttackType attackType = AttackType.Physical;
    public AttackType AttackType
    {
        get { return attackType; }
        set
        {
            // Validate that the value is a defined enum member
            if (System.Enum.IsDefined(typeof(AttackType), value))
            {
                attackType = value;
            }
            else
            {
                Debug.LogWarning($"Invalid AttackType value: {value}. Keeping previous value: {attackType}");
            }
        }
    }

    [SerializeField] int damage = 10;
    public int Damage
    {
        get { return damage; }
        set { damage = value; }
    }

    [SerializeField] float attackRange = 1f;
    public float AttackRange
    {
        get { return attackRange; }
        set { attackRange = Mathf.Max(0, value); }
    }

    [SerializeField] float attackRate = 1f;
    public float AttackRate
    {
        get { return attackRate; }
        set { attackRate = Mathf.Max(0, value); }
    }

    [SerializeField] float attackAnimDelay = .2f;
        public float AttackAnimDelay
    {
        get { return attackAnimDelay; }
        set { attackAnimDelay = value; }
    }

    [SerializeField] float enemyDetectionRange = 20f;
    public float EnemyDetectionRange
    {
        get { return enemyDetectionRange; }
        set { enemyDetectionRange = Mathf.Max(0, value); }
    }

    protected override void OnSpawned()
    {
        //set the sphereCollider used in AttackController for enemy detection to the units detection range
        detectionCollider = GetComponent<SphereCollider>();
        SetWorldSpaceRadius(detectionCollider, enemyDetectionRange);
    }

    new private void OnDestroy()
    {
        base.OnDestroy();
        if (currentTargetHealth != null)
            currentTargetHealth.OnDeath -= HandleNearbyUnitDeath;
    }

    void SetWorldSpaceRadius(SphereCollider col, float worldRadius)
    {
        float maxScale = Mathf.Max(
            col.transform.lossyScale.x,
            col.transform.lossyScale.y,
            col.transform.lossyScale.z
        );

        col.radius = worldRadius / maxScale;
    }

    public override void AttackUnit(GameObject unitToAttack)
    {
        if (!isOwner)
        {
            return;
        }
        if (unitToAttack == null)
        {
            return;
        }
        if (unitToAttack.GetComponent<HealthSystem>())
        {
            PlayAttackEffect();
            unitToAttack.GetComponent<HealthSystem>().TakeDamage(damage, attackType, this.gameObject);
        }
    }

    [ObserversRpc]
    public virtual void PlayAttackEffect()
    {
        if (attackParticle)
        {
            attackParticle.Play();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!isOwner) 
            return;

        if (other is CapsuleCollider)
        {
            var stats = other.GetComponentInParent<UnitStats>();
            if (stats == null) return;

            if (stats == null)
                return;

            if (stats.Team == GetComponent<UnitStats>().Team)
                return;

            if (!enemiesInRange.Contains(stats)) 
                enemiesInRange.Add(stats);

            var health = stats.GetComponent<UnitHealthSystem>();
            if (health != null)
                health.OnDeath += HandleNearbyUnitDeath;

            if (targetToAttack == null)
                SetNewTarget(stats.gameObject);
        }
    }

    //check for new target on target leave circle collider
    private void OnTriggerExit(Collider other)
    {
        if (!isOwner) 
            return;

        if (other is CapsuleCollider)
        {
            var stats = other.GetComponentInParent<UnitStats>();
            if (stats == null) return;

            var health = stats.GetComponent<UnitHealthSystem>();
            if (health != null)
                health.OnDeath -= HandleNearbyUnitDeath;

            enemiesInRange.Remove(stats);

            if (targetToAttack == stats.gameObject)
                PickClosestTarget();
        }
    }

    public void PickClosestTarget()
    {
        float closestDist = float.MaxValue;
        UnitStats closest = null;

        // Clean the list first
        enemiesInRange.RemoveAll(e => e == null || e.gameObject == null);

        foreach (var enemy in enemiesInRange)
        {
            if (enemy == null) 
                continue;

            if (enemy.gameObject == null) 
                continue;

            if (!enemy.gameObject.activeInHierarchy) continue;

            var health = enemy.GetComponent<UnitHealthSystem>();

            if (health == null) 
                continue;

            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closest = enemy;
            }
        }

        if (isOwner)
            SetNewTarget(closest ? closest.gameObject : null);

        SyncTarget(closest ? closest.gameObject : null);
    }

    public void SetNewTarget(GameObject newTarget)
    {
        if (!IsValidTarget(newTarget))
            newTarget = null;

        targetToAttack = newTarget;
    }

    [ObserversRpc]
    public void SyncTarget(GameObject newTarget)
    {
        if (!IsValidTarget(newTarget))
            newTarget = null;

        targetToAttack = newTarget;
    }

    private void HandleNearbyUnitDeath(UnitHealthSystem dead)
    {
        if (!isOwner)
            return;

        // Remove ANY destroyed or matching entries
        enemiesInRange.RemoveAll(u => u == null || u.gameObject == dead.gameObject);

        // If the dead unit was our current target, clear it
        if (targetToAttack == dead.gameObject)
            SetNewTarget(null);

        // Now safely pick a new target
        PickClosestTarget();
    }

    bool IsValidTarget(GameObject obj)
    {
        if (obj == null) return false; // catches fake-null destroyed objects
        if (!obj.activeInHierarchy) return false;

        var health = obj.GetComponent<UnitHealthSystem>();
        if (health == null) return false;

        return true;
    }


    //for debugging
    public void SetIdleMaterial()
    {
        GetComponent<Renderer>().material = idleStateMaterial;
    }

    public void SetFollowMaterial()
    {
        GetComponent<Renderer>().material = followStateMaterial;
    }

    public void SetAttackMaterial()
    {
        GetComponent<Renderer>().material = attackStateMaterial;
    }

    public void SetMovingMaterial()
    {
        GetComponent<Renderer>().material = movingStateMaterial;
    }

    public void SetAttackMovingMaterial()
    {
        GetComponent<Renderer>().material = attackMovingStateMaterial;
    }

    private void OnDrawGizmos()
    {
        //draw follow distance
        Gizmos.color = Color.yellow;

        SphereCollider col = GetComponent<SphereCollider>(); 
        if (col == null) 
            return;

        //should be GetCompenent radius of sphere collider
        float worldRadius = col.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y, transform.lossyScale.z); 
        Gizmos.DrawWireSphere(transform.position + col.center, worldRadius);

        //draw attack distance
        Gizmos.color = Color.red;
        //should be wherever unit range is
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }
}

