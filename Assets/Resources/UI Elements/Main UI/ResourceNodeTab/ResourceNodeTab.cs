using UnityEngine;
using UnityEngine.UIElements;

public class ResourceNodeTab : MonoBehaviour
{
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
        Button backBtn = root.Q<Button>("BackBtn");

        //on button click call building.GetComponent<Building>().MakeExpansion script function that makes expo at location
        createMatterBtn.clicked += () => OnCreateResourceClicked(0);
        createGoldBtn.clicked += () => OnCreateResourceClicked(1);
        createManaBtn.clicked += () => OnCreateResourceClicked(2);
        createOrderBtn.clicked += () => OnCreateResourceClicked(3);
        createChaosBtn.clicked += () => OnCreateResourceClicked(4);
        createDecayBtn.clicked += () => OnCreateResourceClicked(5);
        createCreationBtn.clicked += () => OnCreateResourceClicked(6);
        backBtn.clicked += () => BuildingsManager.Instance.ToggleResourceTabUI(false);
    }

    private void OnCreateResourceClicked(int resourceIndex)
    { 
        BuildingsManager.Instance.MakeResourceBuildingAtNextNode(resourceIndex);
        BuildingsManager.Instance.ToggleResourceTabUI(true);
    }
}