using UnityEngine;
using PurrNet;

public class RangedAttackSystem : UnitAttackSystem
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] float projectileDuration = .25f;

    public override void AttackUnit(GameObject unitToAttack)
    {
        if (!isOwner)
            return;

        if (unitToAttack == null)
            return;

        if (!unitToAttack.TryGetComponent(out HealthSystem _))
            return;

        if (!unitToAttack.TryGetComponent(out NetworkIdentity netId))
            return;

        PlayAttackEffect(netId);
    }

    //Damage logic
    public void ProjectileAttackUnit(NetworkTransform target)
    {
        if (!isOwner)
            return;

        if (target == null)
            return;

        if (!target.TryGetComponent(out UnitHealthSystem health))
            return;

        if (health.UnitCurrentHealth <= 0)
            return;

        health.TakeDamage(Damage, AttackType, gameObject);
    }

    [ObserversRpc]
    public void PlayAttackEffect(NetworkIdentity targetIdentity)
    {
        //unit is spawned?
        if (!isSpawned)
            return;

        //target is valid?
        if (targetIdentity == null || !targetIdentity.isSpawned)
            return;

        Transform targetTransform = targetIdentity.transform;

        FireProjectile(
            transform.position,
            targetTransform.position,
            projectileDuration,
            targetIdentity.GetComponent<NetworkTransform>()
        );
    }

    //each version of the object over the network locally spawn projectile
    public void FireProjectile(Vector3 start, Vector3 end, float travelTime, NetworkTransform target)
    {
        if (target == null)
            return;

        GameObject projectile = Instantiate(
            projectilePrefab,
            start,
            Quaternion.LookRotation(end - start)
        );

        projectile.GetComponent<Projectile>().Init(
            this,
            target,
            start,
            end,
            travelTime
        );
    }
}

