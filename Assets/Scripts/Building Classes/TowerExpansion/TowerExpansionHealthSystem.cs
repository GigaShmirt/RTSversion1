using UnityEngine;

public class TowerExpansionHealthSystem : UnitHealthSystem
{
    public override void UnitDeath()
    {
        GetComponent<ExpansionTower>().CreateExpansionPlot();
        BuildingsManager.Instance.UpdateTowerExpansions();
        base.UnitDeath();
    }
}
