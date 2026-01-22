using UnityEngine;

public enum Resource
{
    Matter,
    Gold,
    Mana,
    Order,
    Chaos,
    Decay,
    Creation
}
public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance { get; private set; }

    [SerializeField] private int matterAmount = 500;
    public IntChangedEvent MatterAmountChanged;
    public int MatterAmount
    {
        get => matterAmount;
        set
        {
            if (matterAmount != value)
            {
                matterAmount = value;
                // Notify Unity’s event system
                MatterAmountChanged?.Invoke(matterAmount);
            }
        }
    }

    [SerializeField] private int goldAmount = 0;
    public IntChangedEvent GoldAmountChanged;
    public int GoldAmount
    {
        get => goldAmount;
        set
        {
            if (goldAmount != value)
            {
                goldAmount = value;
                // Notify Unity’s event system
                GoldAmountChanged?.Invoke(goldAmount);
            }
        }
    }

    [SerializeField] private int manaAmount = 0;
    public IntChangedEvent ManaAmountChanged;
    public int ManaAmount
    {
        get => manaAmount;
        set
        {
            if (manaAmount != value)
            {
                manaAmount = value;
                // Notify Unity’s event system
                ManaAmountChanged?.Invoke(manaAmount);
            }
        }
    }

    [SerializeField] private int orderAmount = 0;
    public IntChangedEvent OrderAmountChanged;
    public int OrderAmount
    {
        get => orderAmount;
        set
        {
            if (orderAmount != value)
            {
                orderAmount = value;
                // Notify Unity’s event system
                OrderAmountChanged?.Invoke(orderAmount);
            }
        }
    }

    [SerializeField] private int chaosAmount = 0;
    public IntChangedEvent ChaosAmountChanged;
    public int ChaosAmount
    {
        get => chaosAmount;
        set
        {
            if (chaosAmount != value)
            {
                chaosAmount = value;
                // Notify Unity’s event system
                ChaosAmountChanged?.Invoke(chaosAmount);
            }
        }
    }

    [SerializeField] private int decayAmount = 0;
    public IntChangedEvent DecayAmountChanged;
    public int DecayAmount
    {
        get => decayAmount;
        set
        {
            if (decayAmount != value)
            {
                decayAmount = value;
                // Notify Unity’s event system
                DecayAmountChanged?.Invoke(decayAmount);
            }
        }
    }

    [SerializeField] private int creationAmount = 0;
    public IntChangedEvent CreationAmountChanged;
    public int CreationAmount
    {
        get => creationAmount;
        set
        {
            if (creationAmount != value)
            {
                creationAmount = value;
                // Notify Unity’s event system
                CreationAmountChanged?.Invoke(creationAmount);
            }
        }
    }
    private void Awake() 
    {
        if (Instance != null && Instance != this)
        { 
            Destroy(gameObject); return; 
        } 
        Instance = this;
    }

    //compare building costs to player resource reserves and return true if player can pay for the building
    public bool CheckUnitCosts(GameObject unit)
    {
        //NOTE ----- this has to be abominable in some shape or fashion but i am tired man, go fix this with a dictionary at some point
        if (unit.GetComponent<ResourceValues>())
        {
            if (MatterAmount >= unit.GetComponent<ResourceValues>().MatterCost
            && GoldAmount >= unit.GetComponent<ResourceValues>().GoldCost
            && ManaAmount >= unit.GetComponent<ResourceValues>().ManaCost
            && OrderAmount >= unit.GetComponent<ResourceValues>().OrderCost
            && ChaosAmount >= unit.GetComponent<ResourceValues>().ChaosCost
            && DecayAmount >= unit.GetComponent<ResourceValues>().DecayCost
            && CreationAmount >= unit.GetComponent<ResourceValues>().CreationCost)
            {
                return true;
            }
            else
            {
                Debug.Log("Not enough resources");
                return false;
            }
        }
        else
        {
            Debug.Log("No component ResourceValues");
            return false;
        }
    }

    public void PayUnitCosts(GameObject unit)
    {
        if (unit.GetComponent<ResourceValues>())
        {
            if (CheckUnitCosts(unit) == true)
            {
                MatterAmount -= unit.GetComponent<ResourceValues>().MatterCost;
                GoldAmount -= unit.GetComponent<ResourceValues>().GoldCost;
                ManaAmount -= unit.GetComponent<ResourceValues>().ManaCost;
                OrderAmount -= unit.GetComponent<ResourceValues>().OrderCost;
                ChaosAmount -= unit.GetComponent<ResourceValues>().ChaosCost;
                DecayAmount -= unit.GetComponent<ResourceValues>().DecayCost;
                CreationAmount -= unit.GetComponent<ResourceValues>().CreationCost;
            }
        }
    }
}
