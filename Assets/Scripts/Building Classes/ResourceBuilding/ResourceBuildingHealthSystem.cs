using UnityEngine;

public class ResourceBuildingHealthSystem : UnitHealthSystem
{
    public override void UnitDeath()
    {
        GetComponent<ResourceBuilding>().CreateBuildingNode();
        base.UnitDeath();
    }
}
