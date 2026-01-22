using System.Diagnostics;
using UnityEngine;
using UnityEngine.UIElements;

public class ResourceHUD : MonoBehaviour
{
    private Label matterAmount;
    private Label goldAmount;
    private Label manaAmount;
    private Label orderAmount;
    private Label chaosAmount;
    private Label decayAmount;
    private Label creationAmount;

    private void Start()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        matterAmount = root.Q<Label>("MatterAmount");
        goldAmount = root.Q<Label>("GoldAmount");
        manaAmount = root.Q<Label>("ManaAmount");
        orderAmount = root.Q<Label>("OrderAmount");
        chaosAmount = root.Q<Label>("ChaosAmount");
        decayAmount = root.Q<Label>("DecayAmount");
        creationAmount = root.Q<Label>("CreationAmount");

        //subscribe to ResourceManager resource changed events
        ResourceManager.Instance.MatterAmountChanged.AddListener(OnMatterAmountChanged);
        ResourceManager.Instance.GoldAmountChanged.AddListener(OnGoldAmountChanged);
        ResourceManager.Instance.ManaAmountChanged.AddListener(OnManaAmountChanged);
        ResourceManager.Instance.OrderAmountChanged.AddListener(OnOrderAmountChanged);
        ResourceManager.Instance.ChaosAmountChanged.AddListener(OnChaosAmountChanged);
        ResourceManager.Instance.DecayAmountChanged.AddListener(OnDecayAmountChanged);
        ResourceManager.Instance.CreationAmountChanged.AddListener(OnCreationAmountChanged);

        //Initialize ui resource labels
        matterAmount.text = ResourceManager.Instance.MatterAmount.ToString();
        goldAmount.text = ResourceManager.Instance.GoldAmount.ToString();
        manaAmount.text = ResourceManager.Instance.ManaAmount.ToString();
        orderAmount.text = ResourceManager.Instance.OrderAmount.ToString();
        chaosAmount.text = ResourceManager.Instance.ChaosAmount.ToString();
        decayAmount.text = ResourceManager.Instance.DecayAmount.ToString();
        creationAmount.text = ResourceManager.Instance.CreationAmount.ToString();
    }

    //events listeners
    private void OnMatterAmountChanged(int newValue)
    {
        matterAmount.text = newValue.ToString();
    }

    private void OnGoldAmountChanged(int newValue)
    {
        goldAmount.text = newValue.ToString();
    }

    private void OnManaAmountChanged(int newValue)
    {
        manaAmount.text = newValue.ToString();
    }

    private void OnOrderAmountChanged(int newValue)
    {
        orderAmount.text = newValue.ToString();
    }

    private void OnChaosAmountChanged(int newValue)
    {
        chaosAmount.text = newValue.ToString();
    }

    private void OnDecayAmountChanged(int newValue)
    {
        decayAmount.text = newValue.ToString();
    }

    private void OnCreationAmountChanged(int newValue)
    {
        creationAmount.text = newValue.ToString();
    }
}
