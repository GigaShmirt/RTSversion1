using PurrNet;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public enum Race
{
    Rodent,
    Reptile,
    Elf,
    Elemental,
    Shroom
}

public enum UnitClass
{
    Warrior,
    Knight,
    Mage,
    Marksman,
    Brigand,
    Cleric,
    Seige
}
public class UnitStats : NetworkIdentity
{
    public static readonly List<GameObject> allSpawnedUnits = new List<GameObject>();

    [SerializeField] GameObject selectionIndicator;
    [SerializeField] GameObject unitUI;

    private MeshRenderer meshRenderer;
    private MaterialPropertyBlock propertyBlock;
    [SerializeField] List<GameObject> teamIndicators = new List<GameObject>();

    private Coroutine flashRoutine;

    public MinimapUpdator minimap;
    private Image icon;

    public UnitMovement Movement;
    public UnitAttackSystem AttackSystem;
    public UnitStateController State;

    [SerializeField] SyncVar<PlayerColor> team = new(PlayerColor.Red, ownerAuth: true);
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

    [SerializeField] string unitName = "Default";
    public string UnitName
    {
        get { return unitName; }
        set { unitName = value; }
    }

    [SerializeField] int size = 1;
    public int Size
    {
        get { return size; }
        set { size = value; }
    }

    [SerializeField] Race race = Race.Rodent;
    public Race Race
    {
        get { return race; }
        set
        {
            // Validate that the value is a defined enum member
            if (System.Enum.IsDefined(typeof(Race), value))
            {
                race = value;
            }
            else
            {
                Debug.LogWarning($"Invalid Race value: {value}. Keeping previous value: {race}");
            }
        }
    }

    [SerializeField] UnitClass unitClass = UnitClass.Warrior;
    public UnitClass UnitClass
    {
        get { return unitClass; }
        set
        {
            // Validate that the value is a defined enum member
            if (System.Enum.IsDefined(typeof(UnitClass), value))
            {
                unitClass = value;
            }
            else
            {
                Debug.LogWarning($"Invalid UnitClass value: {value}. Keeping previous value: {unitClass}");
            }
        }
    }

    private void Awake()
    {
        Movement = GetComponent<UnitMovement>();
        AttackSystem = GetComponent<UnitAttackSystem>();

        if (Movement != null && AttackSystem != null)
        {
            State = new UnitStateController(new Dictionary<UnitState, IUnitState>
            {
                { UnitState.Idle, new IdleState(this) },
                { UnitState.Moving, new MovingState(this) },
                { UnitState.AttackMoving, new AttackMovingState(this) },
                { UnitState.Attacking, new AttackingState(this) }
            });
        }

        propertyBlock = new MaterialPropertyBlock();
        StartCoroutine(CreateIcon());
        team.onChanged += OnTeamChanged;
        OnTeamChanged(team.value);
    }

    protected override void OnSpawned()
    {
        if (isOwner)
            if (State != null)
                State.ChangeState(UnitState.Idle);
    }

    void OnEnable()
    {
        allSpawnedUnits.Add(gameObject);
    }

    private void Update()
    {
        if (State != null)
            State.Tick(Time.deltaTime);
        UpdateIcon();
    }

    void OnDisable()
    {
        allSpawnedUnits.Remove(gameObject);
        icon?.RemoveFromHierarchy();
    }

    private IEnumerator CreateIcon()
    {
        while (MinimapUpdator.Instance.mapWidth == 0)
        {
            yield return null;
        }

        minimap = MinimapUpdator.Instance;
        icon = minimap.CreateIcon(Team);
        Vector2 pos = minimap.WorldToMinimap(transform.position);
        icon.style.left = pos.x - icon.style.width.value.value / 2f; 
        icon.style.top = pos.y - icon.style.height.value.value / 2f;
    }

    private void UpdateIcon()
    {
        if (icon != null)
        {
            Vector2 pos = minimap.WorldToMinimap(transform.position);
            icon.style.left = pos.x;
            icon.style.top = pos.y;
        }
    }

    private void OnTeamChanged(PlayerColor newTeam)
    {
        foreach (GameObject indicator in teamIndicators)
        {
            if (newTeam == PlayerColor.Red)
            {
                meshRenderer = indicator.GetComponent<MeshRenderer>();
                propertyBlock.SetColor("_Color", Color.red);
                icon.image = MinimapUpdator.Instance.redIcon;
            }
            else if (newTeam == PlayerColor.Blue)
            {
                meshRenderer = indicator.GetComponent<MeshRenderer>();
                propertyBlock.SetColor("_Color", Color.blue);
                icon.image = MinimapUpdator.Instance.blueIcon;
            }
            else
            {
                return;
            }
            meshRenderer.SetPropertyBlock(propertyBlock);
            
        }
    }

    public void ToggleSelectionIndicator(bool isVisible)
    {
        selectionIndicator.SetActive(isVisible);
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
        SpriteRenderer sr = selectionIndicator.GetComponent<SpriteRenderer>();
        Color originalColor = sr.color;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.25f);
        sr.color = originalColor;
        selectionIndicator.SetActive(false);
    }

    public void ToggleUI(bool isVisible)
    {
        if (unitUI)
        {
            unitUI.SetActive(isVisible);
        }
    }
}
