using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceBuilding : Building
{
    [SerializeField] public GameObject buildingNode;
    public List<GameObject> resourceProductionUnits = new List<GameObject>();

    public ResourceBar productionBar;
    public GameObject productionBarContainer;
    private Coroutine creationRoutine;

    [SerializeField] GameObject unitToSpawn;
    [SerializeField] int numberOfUnits = 4;
    [SerializeField] float timeToProduce = 8f;
    [SerializeField] private float spawnOffset = 1f;
    [SerializeField] public float spawnRadius = .1f;
    public LayerMask units;
    public LayerMask buildings;

    protected override void OnSpawned()
    {
        if (isOwner)
        {
            for (int i = 0; i < numberOfUnits; i++)
            {
                StartCreationTimer();
            }
        }
    }

    public void CreateBuildingNode()
    {
        if (transform.parent != null)
        {
            GameObject childBuilding = CreateChildBuilding(buildingNode);
            childBuilding.transform.SetParent(transform.parent, true);

            ToggleSelectionIndicator(false);
            Destroy(gameObject, 0f);
        }
    }

    public void StartCreationTimer()
    {
        if (resourceProductionUnits.Count >= numberOfUnits)
            return;

        if (creationRoutine != null)
            return;

        creationRoutine = StartCoroutine(ResourceUnitCreationTimer(timeToProduce));
    }

    private IEnumerator ResourceUnitCreationTimer(float delayTime)
    {
        while (resourceProductionUnits.Count < numberOfUnits)
        {
            productionBarContainer.SetActive(true);

            float currentTime = delayTime;

            // Countdown loop
            while (currentTime > 0f)
            {
                currentTime -= Time.deltaTime;
                UpdateProductionBar(Mathf.CeilToInt(currentTime), Mathf.CeilToInt(delayTime));
                yield return null; // update every frame
            }

            // After the timer finishes, try to create the unit
            bool created = false;
            if (!created)
            {
                created = CreateResourceUnit(unitToSpawn, spawnOffset);
                yield return null; // avoid freezing the game
            }

            productionBarContainer.SetActive(false);
        }
        creationRoutine = null;
    }


    private void UpdateProductionBar(int currentTime, int maxTime)
    {
        productionBar.SetMaxValue(maxTime);
        productionBar.SetCurrentValue(currentTime);
    }
    public bool CreateResourceUnit(GameObject unit, float offset)
    {
        // Try up to 4 different spawn spots in a radius = offset around the building
        const int maxAttempts = 4;

        Vector3 spawnPosition = transform.position;

        bool foundSpot = false;

        int combinedMask = units | buildings;

        for (int i = 0; i < maxAttempts; i++)
        {
            float circleRadius = offset;

            float angle = i * Mathf.PI * 2f / maxAttempts;

            float x = Mathf.Cos(angle) * circleRadius;

            float z = Mathf.Sin(angle) * circleRadius;

            Vector3 localPosition = new Vector3(x, 0, z);

            Vector3 currentPosition = transform.position + localPosition;

            currentPosition.y = 0f; 

            // Check if occupied
            bool isOccupied = Physics.CheckSphere(currentPosition, spawnRadius, combinedMask);

            if (!isOccupied)
            {
                spawnPosition = currentPosition;
                foundSpot = true;
                break;
            }
        }

        if (foundSpot)
        {
            GameObject newUnit = Instantiate(unit, spawnPosition, transform.rotation);
            newUnit.transform.SetParent(transform, true);
            newUnit.GetComponent<UnitStats>().Team = Team;
            resourceProductionUnits.Add(newUnit);
            newUnit.GetComponent<ResourceUnit>().parentBuilding = this.gameObject;
            return true;
        }
        else
        {
            Debug.LogWarning("No free spawn spot found for unit.");
            return false;
        }
    }
}
