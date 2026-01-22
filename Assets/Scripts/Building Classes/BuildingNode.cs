using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class BuildingNode : Building
{
    //should pass a list of objects that buildingnode has access to for units

    //Resource building
    //NOTE ----- At some point I would only like the UI Buttons for resource buildings related to the buildings/units in the list of buildings that is given on game start
    [SerializeField] public List<GameObject> resourceBuildingList = new List<GameObject>();

    protected override void OnSpawned()
    {
        ExpansionTower tower = transform.parent.GetComponent<ExpansionTower>();

        if (tower.childBuildingNodes.Contains(gameObject) == false)
        {
            tower.childBuildingNodes.Add(gameObject);
        }
    }

        new private void OnDestroy()
    {
        transform.parent.GetComponent<ExpansionTower>().childBuildingNodes.Remove(gameObject);
    }

    //create resource building at current position and location and set the resource it will produce
    public void MakeResourceBuilding(int index)
    {
        bool canBuild = ResourceManager.Instance.CheckUnitCosts(resourceBuildingList[index]);
        if (canBuild)
        {
            GameObject childBuilding = CreateChildBuilding(resourceBuildingList[index]);
            childBuilding.transform.SetParent(transform.parent, true);
            ResourceManager.Instance.PayUnitCosts(resourceBuildingList[index]);

            ToggleSelectionIndicator(false);
            Destroy(gameObject, 0f);
        }
    }
}
