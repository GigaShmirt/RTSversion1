using UnityEngine;

public class UnitProductionBuilding : MonoBehaviour
{
    public LayerMask units;
    public LayerMask buildings;

    [SerializeField] Vector3 localSpawnOffset = new Vector3(0, 0, 2);
    [SerializeField] float distanceBetweenUnitSpawn = .3f;

    //BUG ----- will cost resources but wont spawn if spot filled
    public void MakeUnit(GameObject unit)
    {
        bool canBuild = ResourceManager.Instance.CheckUnitCosts(unit);
        if (canBuild)
        {

            Vector3 desired = transform.TransformPoint(localSpawnOffset);

            bool freeLocation = TryFindFreePosition(
                    desired,
                    checkRadius: distanceBetweenUnitSpawn,
                    maxDistance: 5f,
                    ringStep: 0.1f,
                    angleStep: 15f,
                    out Vector3 spawnPos);

            spawnPos.y = 0f;

            if (freeLocation)
            {
                ResourceManager.Instance.PayUnitCosts(unit);
                GameObject newUnit = Instantiate(unit, spawnPos, Quaternion.identity);
                newUnit.GetComponent<UnitStats>().Team = GetComponent<Building>().Team;
            }
        }
    }

    public static bool TryFindFreePosition(
        Vector3 center,
        float checkRadius,
        float maxDistance,
        float ringStep,
        float angleStep,
        out Vector3 result)
    {
        // Check the center first
        if (!Physics.CheckSphere(center, checkRadius))
        {
            result = center;
            return true;
        }

        // Expand outward in rings
        for (float r = ringStep; r <= maxDistance; r += ringStep)
        {
            // Sweep around the circle
            for (float angle = 0; angle < 360f; angle += angleStep)
            {
                float rad = angle * Mathf.Deg2Rad;

                Vector3 offset = new Vector3(
                    Mathf.Cos(rad) * r,
                    0f,
                    Mathf.Sin(rad) * r
                );

                Vector3 testPos = center + offset;

                if (!Physics.CheckSphere(testPos, checkRadius))
                {
                    result = testPos;
                    return true;
                }
            }
        }

        result = Vector3.zero;
        return false;
    }
}
