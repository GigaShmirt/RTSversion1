using UnityEngine;
using UnityEngine.UIElements;

public class ExpansionPlotUI : MonoBehaviour
{
    //reference to parent building object
    [SerializeField] private GameObject building;
    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        Button createExpansionBtn = root.Q<Button>("CreateExpansionBtn");

        //on button click call building.GetComponent<Building>().MakeExpansion script function that makes expo at location
        createExpansionBtn.clicked += () => building.GetComponent<ExpansionPlot>().MakeExpansion();
    }
}
