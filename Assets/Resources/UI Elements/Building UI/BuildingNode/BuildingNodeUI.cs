using UnityEngine;
using UnityEngine.UIElements;

public class BuildingNodeUI : MonoBehaviour
{
    //reference to parent building object
    [SerializeField] private GameObject building;
    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        Button createMatterBtn = root.Q<Button>("CreateMatterBtn");
        Button createGoldBtn = root.Q<Button>("CreateGoldBtn");
        Button createManaBtn = root.Q<Button>("CreateManaBtn");
        Button createOrderBtn = root.Q<Button>("CreateOrderBtn");
        Button createChaosBtn = root.Q<Button>("CreateChaosBtn");
        Button createDecayBtn = root.Q<Button>("CreateDecayBtn");
        Button createCreationBtn = root.Q<Button>("CreateCreationBtn");

        //on button click call building.GetComponent<Building>().MakeExpansion script function that makes expo at location
        createMatterBtn.clicked += () => building.GetComponent<BuildingNode>().MakeResourceBuilding(0);
        createGoldBtn.clicked += () => building.GetComponent<BuildingNode>().MakeResourceBuilding(1);
        createManaBtn.clicked += () => building.GetComponent<BuildingNode>().MakeResourceBuilding(2);
        createOrderBtn.clicked += () => building.GetComponent<BuildingNode>().MakeResourceBuilding(3);
        createChaosBtn.clicked += () => building.GetComponent<BuildingNode>().MakeResourceBuilding(4);
        createDecayBtn.clicked += () => building.GetComponent<BuildingNode>().MakeResourceBuilding(5);
        createCreationBtn.clicked += () => building.GetComponent<BuildingNode>().MakeResourceBuilding(6);
    }
}
