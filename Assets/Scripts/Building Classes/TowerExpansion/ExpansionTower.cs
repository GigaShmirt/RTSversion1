using System.Collections.Generic;
using UnityEngine;
using PurrNet;
using Unity.VisualScripting;

public class ExpansionTower : Building
{
    [SerializeField] public GameObject expansionPlot;
    [SerializeField] public GameObject buildingNode;
    public List<GameObject> childBuildingNodes = new List<GameObject>();

    [SerializeField] int numberOfBuildingNodes = 6;

    protected override void OnSpawned()
    {
        if (isOwner)
        {
            //get a circle around the building and create 6 building nodes as children at 6 equal positions
            CreateBuildingNodes(numberOfBuildingNodes);
            //removed from this list on death in TowerExpansionHealthSystem
            if (BuildingsManager.Instance.allTowerExpansions.Contains(gameObject) == false)
                BuildingsManager.Instance.allTowerExpansions.Add(gameObject);
        }
    }

    new private void OnDestroy()
    {
        BuildingsManager.Instance.allTowerExpansions.Remove(gameObject);
    }

    //creates building nodes in a circle around self, splitting the circle into pieces depending on passed value
    public void CreateBuildingNodes(int nodesNumber)
    {
        for (int i = 0; i < nodesNumber; i++)
        {
            float circleRadius = 2f; // Hard code radius of the circle

            float angle = i * Mathf.PI * 2f / nodesNumber;

            float x = Mathf.Cos(angle) * circleRadius;

            float z = Mathf.Sin(angle) * circleRadius;

            Vector3 localPosition = new Vector3(x, 0, z);

            Vector3 worldPosition = transform.position + localPosition;

            //worldPosition.y = buildingNode.transform.position.y;

            GameObject childBuilding = CreateChildBuilding(buildingNode, worldPosition.x, worldPosition.z);
            childBuilding.transform.SetParent(transform, true);
        }
    }

    public void CreateExpansionPlot()
    {
        GameObject childBuilding = CreateChildBuilding(expansionPlot);

        ToggleSelectionIndicator(false);
        Destroy(gameObject, 0f);
    }
}
