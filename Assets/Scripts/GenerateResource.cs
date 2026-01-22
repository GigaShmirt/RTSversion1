using PurrNet;
using UnityEngine;

public class GenerateResource : NetworkIdentity
{
    [SerializeField] GameObject resourceManager;
    [SerializeField] Resource resource;
    public Resource Resource
    {
        get { return resource; }
        set
        {
            // Validate that the value is a defined enum member
            if (System.Enum.IsDefined(typeof(Resource), value))
            {
                resource = value;
            }
            else
            {
                Debug.LogWarning($"Invalid Resource value: {value}. Keeping previous value: {resource}");
            }
        }
    }

    //createResourceTimer and timeBetweenCreation msut be same value
    [SerializeField] float createResourceTimer = .25f;
    [SerializeField] float timeBetweenCreation = .25f;
    [SerializeField] int creationAmount = 1;

    void Update()
    {
        if (isOwner)
        {
            CreateResource();
        }
    }

    private void CreateResource()
    {
        if (createResourceTimer <= 0 && ResourceManager.Instance != null)
        {
            switch (resource)
            {
                case Resource.Matter:
                    ResourceManager.Instance.MatterAmount += creationAmount;
                    break;
                case Resource.Gold:
                    ResourceManager.Instance.GoldAmount += creationAmount;
                    break;
                case Resource.Mana:
                    ResourceManager.Instance.ManaAmount += creationAmount;
                    break;
                case Resource.Order:
                    ResourceManager.Instance.OrderAmount += creationAmount;
                    break;
                case Resource.Chaos:
                    ResourceManager.Instance.ChaosAmount += creationAmount;
                    break;
                case Resource.Decay:
                    ResourceManager.Instance.DecayAmount += creationAmount;
                    break;
                case Resource.Creation:
                    ResourceManager.Instance.CreationAmount += creationAmount;
                    break;
                default:
                    Debug.Log("Set Resource Building Hit Default");
                    break;
            }
            createResourceTimer = timeBetweenCreation;
        }
        else
        {
            createResourceTimer -= Time.deltaTime;
        }
    }
}
