using UnityEngine;

public class ResourceValues : MonoBehaviour
{
    [SerializeField] int matterCost = 0;
    public int MatterCost
    {
        get { return matterCost; }
        set { matterCost = Mathf.Max(0, value); }
    }

    [SerializeField] int goldCost = 0;
    public int GoldCost
    {
        get { return goldCost; }
        set { goldCost = Mathf.Max(0, value); }
    }

    [SerializeField] int manaCost = 0;
    public int ManaCost
    {
        get { return manaCost; }
        set { manaCost = Mathf.Max(0, value); }
    }

    [SerializeField] int orderCost = 0;
    public int OrderCost
    {
        get { return orderCost; }
        set { orderCost = Mathf.Max(0, value); }
    }

    [SerializeField] int chaosCost = 0;
    public int ChaosCost
    {
        get { return chaosCost; }
        set { chaosCost = Mathf.Max(0, value); }
    }

    [SerializeField] int decayCost = 0;
    public int DecayCost
    {
        get { return decayCost; }
        set { decayCost = Mathf.Max(0, value); }
    }

    [SerializeField] int creationCost = 0;
    public int CreationCost
    {
        get { return creationCost; }
        set { creationCost = Mathf.Max(0, value); }
    }
}
