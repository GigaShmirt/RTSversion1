using PurrNet;
using UnityEngine;

public enum AttackType
{
    Physical,
    Magic
}

public abstract class AttackSystem : NetworkIdentity
{
    public abstract void AttackUnit(GameObject unitToAttack);
}
