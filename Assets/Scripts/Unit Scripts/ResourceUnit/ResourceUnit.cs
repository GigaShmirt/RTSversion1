using UnityEngine;

public class ResourceUnit : MonoBehaviour
{
    public GameObject parentBuilding;

    private void OnDestroy()
    {
        //start making another resource production unit
        if (parentBuilding != null && parentBuilding.activeInHierarchy)
        {
            parentBuilding.GetComponent<ResourceBuilding>().resourceProductionUnits.Remove(this.gameObject);
            parentBuilding.GetComponent<ResourceBuilding>().StartCreationTimer();
        }
    }
}
