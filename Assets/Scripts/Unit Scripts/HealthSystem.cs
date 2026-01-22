using UnityEngine;
using PurrNet;

public abstract class HealthSystem : NetworkIdentity
{
    public abstract void TakeDamage(int damage, AttackType attackType, GameObject attacker);
}
