using System;
using UnityEngine;
using UnityEngine.UIElements;

public class UnitsTabUI : MonoBehaviour
{
    
    private void OnEnable()
    {
        var mgr = BuildingsManager.Instance;

        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        Button goToResourceTab = root.Q<Button>("ResourceTabBtn");
        Button createUnit0 = root.Q<Button>("UnitBtn0");
        Button createUnit1 = root.Q<Button>("UnitBtn1");
        Button createUnit2 = root.Q<Button>("UnitBtn2");
        Button createUnit3 = root.Q<Button>("UnitBtn3");

        try 
        {
            createUnit0.text = mgr.buildableUnits[0].GetComponent<UnitStats>().UnitName;
            createUnit1.text = mgr.buildableUnits[1].GetComponent<UnitStats>().UnitName;
            createUnit2.text = mgr.buildableUnits[2].GetComponent<UnitStats>().UnitName;
            createUnit3.text = mgr.buildableUnits[3].GetComponent<UnitStats>().UnitName;
        }
        catch (Exception ex)
        { 
            Debug.LogException(ex);
        }

        goToResourceTab.clicked += () => BuildingsManager.Instance.ToggleResourceTabUI(true);
        createUnit0.clicked += () => TryToProduceUnit(0);
        createUnit1.clicked += () => TryToProduceUnit(1);
        createUnit2.clicked += () => TryToProduceUnit(2);
        createUnit3.clicked += () => TryToProduceUnit(3);
    }

    private void TryToProduceUnit(int index)
    {
        var mgr = BuildingsManager.Instance;
        // Validate tower list
        if (mgr.allTowerExpansions == null || mgr.allTowerExpansions.Count == 0)
        {
            Debug.Log("No tower to produce from");
            return;
        }

        // Validate unit index
        if (index < 0 || index >= mgr.buildableUnits.Count)
        {
            Debug.Log("No unit at that index");
            return;
        }

        var tower = mgr.allTowerExpansions[0];
        if (tower == null)
        {
            Debug.Log("No tower to produce from");
            return;
        }

        var unitPrefab = mgr.buildableUnits[index];
        if (unitPrefab == null)
        {
            Debug.Log("No unit at that index");
            return;
        }

        var producer = tower.GetComponent<UnitProductionBuilding>();
        if (producer == null)
        {
            Debug.Log("Tower cannot produce units");
            return;
        }

        // Finally produce the unit
        producer.MakeUnit(unitPrefab);
    }
}
