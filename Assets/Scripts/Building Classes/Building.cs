using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using PurrNet;
using System.Collections;

public class Building : NetworkIdentity
{
    [SerializeField] GameObject buildingUI;

    [SerializeField] public GameObject resourceManager;

    [SerializeField] GameObject selectionIndicator;

    private MeshRenderer meshRenderer;
    private MaterialPropertyBlock propertyBlock;
    [SerializeField] List<GameObject> teamIndicators = new List<GameObject>();

    private Coroutine flashRoutine;

    public MinimapUpdator minimap;
    private Image icon;

    [SerializeField] public SyncVar<PlayerColor> team = new(PlayerColor.Red);
    public PlayerColor Team
    {
        get { return team.value; }
        set
        {
            // Validate that the value is a defined enum member
            if (System.Enum.IsDefined(typeof(PlayerColor), value))
            {
                team.value = value;
            }
            else
            {
                Debug.LogWarning($"Invalid Team value: {value}. Keeping previous value: {team.value}");
            }
        }
    }

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();
        team.onChanged += OnTeamChanged;
    }

    private void Start()
    {
        minimap = MinimapUpdator.Instance;
        StartCoroutine(CreateIcon());
        OnTeamChanged(team.value);
    }

    private IEnumerator CreateIcon()
    {
        while (MinimapUpdator.Instance.mapWidth == 0 || Team == PlayerColor.None)
        {
            yield return null;
        }

        minimap = MinimapUpdator.Instance; 
        icon = minimap.CreateIcon(Team);
        Vector2 pos = minimap.WorldToMinimap(transform.position);
        icon.style.left = pos.x - icon.style.width.value.value / 2f;
        icon.style.top = pos.y - icon.style.height.value.value / 2f;
    }

    public void OnTeamChanged(PlayerColor newTeam)
    {
        foreach (GameObject indicator in teamIndicators)
        {
            if (newTeam == PlayerColor.Red)
            {
                meshRenderer = indicator.GetComponent<MeshRenderer>();
                propertyBlock.SetColor("_Color", Color.red);
            }
            else if (newTeam == PlayerColor.Blue)
            {
                meshRenderer = indicator.GetComponent<MeshRenderer>();
                propertyBlock.SetColor("_Color", Color.blue);
            }
            else
            {
                return;
            }
            meshRenderer.SetPropertyBlock(propertyBlock);
        }
    }

    //Spawn child on top of parent location
    public GameObject CreateChildBuilding(GameObject building)
    {
        Vector3 spawnPosition = transform.position;
        spawnPosition.y = building.transform.position.y;
        GameObject childBuilding = Instantiate(building, spawnPosition, transform.rotation);
        childBuilding.GetComponent<Building>().Team = Team;
        return childBuilding;
    }

    //Spawn child at passed coordinates of x and z
    public GameObject CreateChildBuilding(GameObject building, float x, float z)
    {
        Vector3 spawnPosition;
        spawnPosition.x = x;
        spawnPosition.z = z;
        spawnPosition.y = building.transform.position.y;
        GameObject childBuilding = Instantiate(building, spawnPosition, transform.rotation);
        childBuilding.GetComponent<Building>().Team = Team;
        return childBuilding;
    }

    public void ToggleUI(bool isVisible)
    {
        if (buildingUI)
        {
            buildingUI.SetActive(isVisible);
        }
    }

    public void ToggleSelectionIndicator(bool isVisible)
    {
        if (selectionIndicator)
        {
            selectionIndicator.SetActive(isVisible);
        }
        BuildingsManager.Instance.ToggleUI(!isVisible);
    }
    public void ToggleSelectionIndicatorRed()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }
        selectionIndicator.SetActive(true);
        flashRoutine = StartCoroutine(FlashRed());
    }

    private IEnumerator FlashRed()
    {
        Renderer r = selectionIndicator.GetComponent<Renderer>();
        Color originalColor = r.material.color;
        r.material.color = Color.red;
        yield return new WaitForSeconds(0.5f);
        r.material.color = originalColor;
        selectionIndicator.SetActive(false);
    }
}
