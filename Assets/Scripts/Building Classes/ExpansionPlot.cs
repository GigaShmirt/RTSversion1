using System.Runtime.Serialization;
using UnityEngine;

public class ExpansionPlot : Building
{
    
    [SerializeField] protected GameObject expansionTower;

    //hardcode offset to allow building to spawn at ground level

    //create expansion tower at current position and location
    public void MakeExpansion()
    {
        bool canBuild = ResourceManager.Instance.CheckUnitCosts(expansionTower);
        if (canBuild)
        {
            GameObject childBuilding = CreateChildBuilding(expansionTower);
            ResourceManager.Instance.PayUnitCosts(expansionTower);

            ToggleSelectionIndicator(false);
            Destroy(gameObject, 0f);
        }
    }

    public void NoCostMakeExpansion()
    {
        GameObject childBuilding = CreateChildBuilding(expansionTower);

        ToggleSelectionIndicator(false);
        Destroy(gameObject, 0f);
    }
}
