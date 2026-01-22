using UnityEngine;
using System.Collections;
using PurrNet;

public class Projectile : MonoBehaviour
{
    private Vector3 start;
    private float travelTime;

    public RangedAttackSystem owner;
    public NetworkTransform target;
    private NetworkIdentity targetIdentity;

    public void Init(RangedAttackSystem owner, NetworkTransform target, Vector3 start, Vector3 end, float travelTime)
    {
        this.owner = owner;
        this.target = target;
        this.start = start;
        this.travelTime = travelTime;

        // Cache identity once — safer & faster
        targetIdentity = target != null ? target.GetComponent<NetworkIdentity>() : null;

        StartCoroutine(Fly());
    }

    private IEnumerator Fly()
    {
        float t = 0f;

        while (t < 1f)
        {
            // Target destroyed or despawned?
            if (target == null || targetIdentity == null || !targetIdentity.isSpawned)
            {
                Destroy(gameObject);
                yield break;
            }

            t += Time.deltaTime / travelTime;

            // Safe because we validated above
            Vector3 currentEnd = target.transform.position;

            transform.position = Vector3.Lerp(start, currentEnd, t);

            Vector3 dir = currentEnd - transform.position;
            if (dir.sqrMagnitude > 0.01f)
                transform.forward = dir;

            yield return null;
        }

        // Apply damage only if target is still valid
        if (target != null && targetIdentity != null && targetIdentity.isSpawned)
        {
            owner.ProjectileAttackUnit(target);
        }

        Destroy(gameObject);
    }
}
