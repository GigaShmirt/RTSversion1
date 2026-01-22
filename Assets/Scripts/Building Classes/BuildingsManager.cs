using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UIElements;
using PurrNet;

public class BuildingsManager : NetworkIdentity
{
    public static BuildingsManager Instance { get; private set; }

    [SerializeField] GameObject unitsBuildingsUI;
    [SerializeField] GameObject ResourceTabUI;
    [SerializeField] GameObject UnitsTabUI;

    [SerializeField] public List<GameObject> buildableUnits = new List<GameObject>();

    [SerializeField] public List<GameObject> allTowerExpansions = new List<GameObject>();

    [SerializeField] public List<GameObject> startingTowerPlots = new List<GameObject>();

    private void Awake()
    {
        Instance = this;
    }

    //loop through allTowerExpansions to get next available node, call MakeResourceBuilding at that node
    public void MakeResourceBuildingAtNextNode(int index)
    {
        UpdateTowerExpansions();

        foreach (GameObject obj in allTowerExpansions)
        {
            ExpansionTower tower = obj.GetComponent<ExpansionTower>();
            foreach (GameObject node in tower.childBuildingNodes)
            {
                if (node == null)
                    continue;

                node.GetComponent<BuildingNode>().MakeResourceBuilding(index);
                    return;
            }
        }
        //if reached here, no child nodes left
        Debug.Log("No nodes left to build on");
    }

    [ObserversRpc]
    public void UpdateTowerExpansions()
    {
        List<GameObject> toRemove = new List<GameObject>();

        foreach (GameObject tower in allTowerExpansions)
        {
            if (tower == null || tower.activeInHierarchy == false)
                toRemove.Add(tower);
        }

        foreach (GameObject tower in toRemove)
            allTowerExpansions.Remove(tower);
    }


    public void ToggleUI(bool isVisible)
    {
        if (unitsBuildingsUI)
        {
            unitsBuildingsUI.SetActive(isVisible);
            ResourceTabUI.SetActive(false);
            UnitsTabUI.SetActive(true);
        }
    }

    public void ToggleResourceTabUI(bool isVisible)
    {
        if (ResourceTabUI)
        {
            ResourceTabUI.SetActive(isVisible);
            UnitsTabUI.SetActive(!isVisible);
        }
    }
}
