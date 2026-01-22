using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class MinimapUpdator : MonoBehaviour
{
    public static MinimapUpdator Instance { get; private set; }

    [Header("World Bounds")]
    public Vector2 worldMin;
    public Vector2 worldMax;

    private VisualElement minimapRoot;
    private VisualElement iconContainer;

    public bool isLeftMouseHeld = false;
    public bool isRightMouseHeld = false;

    [SerializeField] public Texture2D redIcon;
    [SerializeField] public Texture2D blueIcon;

    public float mapWidth;
    public float mapHeight;

    private void Awake()
    {
        Instance = this;

        var uiDoc = GetComponent<UIDocument>();
        minimapRoot = uiDoc.rootVisualElement.Q<VisualElement>("MinimapBackground");
        iconContainer = uiDoc.rootVisualElement.Q<VisualElement>("IconContainer");

        minimapRoot.RegisterCallback<GeometryChangedEvent>(evt =>
        {
            mapWidth = minimapRoot.resolvedStyle.width;
            mapHeight = minimapRoot.resolvedStyle.height;

            Debug.Log($"Minimap size resolved: {mapWidth} x {mapHeight}");
        });
    }

    private void OnEnable()
    {
        minimapRoot.RegisterCallback<PointerDownEvent>(OnMinimapLeftClickDown);
        minimapRoot.RegisterCallback<PointerUpEvent>(OnMinimapLeftClickUp);

        minimapRoot.RegisterCallback<PointerDownEvent>(OnMinimapRightClickDown);
        minimapRoot.RegisterCallback<PointerUpEvent>(OnMinimapRightClickUp);
    }

    private void OnDisable()
    {
        minimapRoot.UnregisterCallback<PointerDownEvent>(OnMinimapLeftClickDown);
        minimapRoot.UnregisterCallback<PointerUpEvent>(OnMinimapLeftClickUp);

        minimapRoot.UnregisterCallback<PointerDownEvent>(OnMinimapRightClickDown);
        minimapRoot.UnregisterCallback<PointerUpEvent>(OnMinimapRightClickUp);
    }

    private void MinimapLeftClicked(Vector3 pos)
    {
        if (UnitSelectionManager.Instance.attackMove == false)
        {
            RTSCameraController.Instance.HandleMinimapLeftClickMovement(pos);
        }
        else
        {
            UnitSelectionManager.Instance.HandleMinimapLeftClick(pos);
            minimapRoot.UnregisterCallback<PointerMoveEvent>(OnMinimapLeftClickHeld);
        }
    }

    private void MinimapRightClicked(Vector3 pos)
    {
        if (UnitSelectionManager.Instance.attackMove == false)
        {
            UnitSelectionManager.Instance.HandleMinimapRightClick(pos);
        }
        else
        {
            RTSCameraController.Instance.HandleMinimapRightClickMovement(pos);
        }
    }

    private void MinimapRightClickHeld(Vector3 pos)
    {
        if (UnitSelectionManager.Instance.attackMove == true)
        {
            RTSCameraController.Instance.HandleMinimapRightClickMovement(pos);
        }
    }

    private void OnMinimapLeftClickDown(PointerDownEvent evt)
    {
        if (evt.button != 0)
            return;

        isLeftMouseHeld = true;
        minimapRoot.CapturePointer(evt.pointerId);
        minimapRoot.RegisterCallback<PointerMoveEvent>(OnMinimapLeftClickHeld);

        Vector2 localPos = evt.localPosition;
        Vector3 worldPos = MinimapToWorld(localPos);
        MinimapLeftClicked(worldPos);
    }

    private void OnMinimapLeftClickHeld(PointerMoveEvent evt)
    {
        if (!isLeftMouseHeld) 
            return;

        Vector2 localPos = evt.localPosition;
        Vector3 worldPos = MinimapToWorld(localPos);
        MinimapLeftClicked(worldPos);
    }

    private void OnMinimapLeftClickUp(PointerUpEvent evt)
    {
        if (evt.button != 0) return;

        isLeftMouseHeld = false;
        minimapRoot.ReleasePointer(evt.pointerId);
        minimapRoot.UnregisterCallback<PointerMoveEvent>(OnMinimapLeftClickHeld);
    }

    private void OnMinimapRightClickDown(PointerDownEvent evt)
    {
        if (evt.button != 1)
            return;

        isRightMouseHeld = true;
        minimapRoot.CapturePointer(evt.pointerId);
        minimapRoot.RegisterCallback<PointerMoveEvent>(OnMinimapRightClickHeld);

        Vector2 localPos = evt.localPosition;
        Vector3 worldPos = MinimapToWorld(localPos);
        MinimapRightClicked(worldPos);
    }

    private void OnMinimapRightClickHeld(PointerMoveEvent evt)
    {
        if (!isRightMouseHeld)
            return;

        Vector2 localPos = evt.localPosition;
        Vector3 worldPos = MinimapToWorld(localPos);
        MinimapRightClickHeld(worldPos);
    }

    private void OnMinimapRightClickUp(PointerUpEvent evt)
    {
        if (evt.button != 1) return;

        isRightMouseHeld = false;
        minimapRoot.ReleasePointer(evt.pointerId);
        minimapRoot.UnregisterCallback<PointerMoveEvent>(OnMinimapRightClickHeld);
    }

    public Vector2 WorldToMinimap(Vector3 worldPos)
    {
        float nx = 1f - Mathf.InverseLerp(worldMin.x, worldMax.x, worldPos.x);
        float nz = Mathf.InverseLerp(worldMin.y, worldMax.y, worldPos.z);

        float uiX = nx * mapWidth;
        float uiY = nz * mapHeight;

        return new Vector2(uiX, uiY);
    }

    public Vector3 MinimapToWorld(Vector2 minimapPos)
    {
        float nx = minimapPos.x / mapWidth;
        float nz = minimapPos.y / mapHeight;

        float worldX = Mathf.Lerp(worldMin.x, worldMax.x, 1f - nx);

        float worldZ = Mathf.Lerp(worldMin.y, worldMax.y, nz);

        return new Vector3(worldX, 0f, worldZ);
    }


    public Image CreateIcon(PlayerColor color)
    {
        Image icon = new Image();
        icon.style.width = 3;
        icon.style.height = 3;
        icon.style.position = Position.Absolute;
        icon.pickingMode = PickingMode.Ignore;

        icon.style.backgroundColor = Color.black;

        if (color == PlayerColor.Red)
        {
            icon.image = redIcon;
        }
        else if (color == PlayerColor.Blue)
        {
            icon.image = blueIcon;
        }
        iconContainer.Add(icon);
        return icon;
    }

    public Image CreateBuildingIcon(PlayerColor color)
    {
        Image icon = new Image();
        icon.style.position = Position.Absolute;
        icon.pickingMode = PickingMode.Ignore;

        icon.style.backgroundColor = Color.black;

        if (color == PlayerColor.Red)
        {
            icon.image = redIcon;
        }
        else if (color == PlayerColor.Blue)
        {
            icon.image = blueIcon;
        }
        iconContainer.Add(icon);
        return icon;
    }
}