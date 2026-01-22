using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Unity.Cinemachine;

public class UnitSelectionManager : MonoBehaviour
{
    public static UnitSelectionManager Instance { get; private set; }

    public List<GameObject> unitsSelectedList = new List<GameObject>();

    [SerializeField] public GameObject playerReference;



    public LayerMask unit;
    public LayerMask ground;
    public LayerMask building;

    private PlayerColor team = PlayerColor.None;
    public PlayerColor Team
    {
        get { return team; }
        set
        {
            // Validate that the value is a defined enum member
            if (System.Enum.IsDefined(typeof(PlayerColor), value))
            {
                team = value;
            }
            else
            {
                Debug.LogWarning($"Invalid Team value: {value}. Keeping previous value: {team}");
            }
        }
    }

    public GameObject groundMarker;
    Camera mainCamera;

    bool shiftHeld = false;
    public bool attackMove = false;
    [SerializeField] public Texture2D attackCursor;
    [SerializeField] public Texture2D defaultCursor;

    //drag select variables
    public RectTransform selectionBox;

    private Vector2 startPos;
    private Vector2 endPos;

    [SerializeField] private float dragThreshold = 10f;
    private bool isDragging = false;

    private void Awake()
    {
        Instance = this;
        Cursor.SetCursor(defaultCursor, Vector2.zero, CursorMode.Auto);
    }

    private void Start()
    {
        mainCamera = Camera.main;
        selectionBox.gameObject.SetActive(false);
    }

    private void Update()
    {
        shiftHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        RaycastHit updateCastHit;
        Ray updateRay = mainCamera.ScreenPointToRay(Input.mousePosition);

        int updateCombinedMask = ground | unit | building;

        //display attack cursor if mouse hovering over enemy
        if (unitsSelectedList.Count > 0 && AtleastOneOffensiveUnit(unitsSelectedList))
        {
            if (Physics.Raycast(updateRay, out updateCastHit, Mathf.Infinity, updateCombinedMask))
            {
                GameObject hitObject = updateCastHit.collider.gameObject;

                if (hitObject.GetComponent<UnitStats>())
                {
                    if (updateCastHit.collider.gameObject.GetComponent<UnitStats>().Team != playerReference.GetComponent<Player>().PlayerColor)
                    {
                        Cursor.SetCursor(attackCursor, Vector2.zero, CursorMode.Auto);
                    }
                }
                else if (hitObject.GetComponent<Building>() && hitObject.GetComponent<HealthSystem>())
                {
                    if (updateCastHit.collider.gameObject.GetComponent<Building>().Team != playerReference.GetComponent<Player>().PlayerColor)
                    {
                        Cursor.SetCursor(attackCursor, Vector2.zero, CursorMode.Auto);
                    }
                }
                else if (attackMove == false)
                {
                    Cursor.SetCursor(defaultCursor, Vector2.zero, CursorMode.Auto);
                }
                else { }
            }
        }

        if (Input.GetKey(KeyCode.A) && unitsSelectedList.Count > 0)
        {
            SetAttackMove(true);
        }

        if (MinimapUpdator.Instance.isLeftMouseHeld)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            //get start pos for drag select
            startPos = Input.mousePosition;
            isDragging = false; // not dragging yet
        }

        //update selection box end position if mouse held down
        if (Input.GetMouseButton(0))
        {
            endPos = Input.mousePosition;

            if (!isDragging)
            {
                if (Vector2.Distance(startPos, endPos) > dragThreshold)
                {
                    isDragging = true;
                    selectionBox.gameObject.SetActive(true);
                }
            }

            if (isDragging)
            {
                UpdateSelectionBox();
            }
        }

        //left mouse up, call drag select
        if (Input.GetMouseButtonUp(0))
        {
            if (isDragging)
            {
                DragSelect();
                selectionBox.gameObject.SetActive(false);
            }
            else
            {
                //Hit UI element, don't select
                if (EventSystem.current.IsPointerOverGameObject())
                {
                    return;
                }
                // Treat as a normal click
                HandleLeftClick();
            }
        }
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        HandleRightClick();
    }

    public void HandleMinimapRightClick(Vector3 minimapPos)
    {
        if (unitsSelectedList.Count > 0)
        {
            MoveSelected(minimapPos);
        }
    }

    public void HandleMinimapLeftClick(Vector3 minimapPos)
    {
        if (unitsSelectedList.Count > 0)
        {
            MoveSelected(minimapPos);
        }
    }

    private void HandleLeftClick()
    {
        RaycastHit castHit;
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        int combinedMask = ground | unit | building;
        //send raycast with the combinedMast of clickable, building, ground
        //NOTE ----- ADD AN ENVIRONMENTAL OBSTACLE LAYER OF SOME KIND
        if (Physics.Raycast(ray, out castHit, Mathf.Infinity, combinedMask))
        {

            GameObject hitObject = castHit.collider.gameObject;

            //if attack move is true and ground was left clicked, move all selected units
            if (attackMove == true && hitObject.layer == LayerMask.NameToLayer("Ground") && unitsSelectedList.Count > 0)
            {
                MoveSelected(castHit.point);
            }
            //left clicked a unit
            else if (hitObject.layer == LayerMask.NameToLayer("Unit"))
            {
                //check if unit is the same color/team as the player this script is attached to
                if (castHit.collider.gameObject.GetComponent<UnitStats>().Team == playerReference.GetComponent<Player>().PlayerColor)
                {
                    //if neither shift key is held, normal select
                    if (!shiftHeld)
                    {
                        DeselectAll();
                        //select unit by getting the gameObject hit by the raycast and adding it to unitsSelectedList
                        SelectUnit(castHit.collider.gameObject, true);
                    }
                    //multi select if shift held
                    else
                    {
                        if (unitsSelectedList.Contains(castHit.collider.gameObject))
                        {
                            SelectUnit(castHit.collider.gameObject, false);
                        }
                        else
                        {
                            SelectUnit(castHit.collider.gameObject, true);
                        }
                    }
                }
            }

            //left clicked a building
            else if (hitObject.layer == LayerMask.NameToLayer("Building"))
            {
                if (castHit.collider.gameObject.GetComponent<Building>().Team == playerReference.GetComponent<Player>().PlayerColor)
                {
                    //if neither shift key is held, normal select
                    if (!shiftHeld)
                    {
                        DeselectAll();
                        //select unit by getting the gameObject hit by the raycast and adding it to unitsSelectedList
                        SelectUnit(castHit.collider.gameObject, true);
                    }
                    //multi select if shift held
                    else
                    {
                        if (unitsSelectedList.Contains(castHit.collider.gameObject))
                        {
                            SelectUnit(castHit.collider.gameObject, false);
                        }
                        else
                        {
                            SelectUnit(castHit.collider.gameObject, true);
                        }
                    }
                }
            }
            else
            {
                DeselectAll();
            }
        }
    }

    private void HandleRightClick()
    {
        RaycastHit castHit;
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        int combinedMask = ground | unit | building;

        if (unitsSelectedList.Count > 0 && AtleastOneOffensiveUnit(unitsSelectedList))
        {
            if (Physics.Raycast(ray, out castHit, Mathf.Infinity, combinedMask))
            {
                GameObject hitObject = castHit.collider.gameObject;

                if (Input.GetMouseButtonDown(1))
                {
                    //right clicked so reset attack move
                    SetAttackMove(false);
                    //If you right clicked on unit/building that isnt same team, set every unit target to that enemy
                    if (hitObject.layer == LayerMask.NameToLayer("Unit"))
                    {
                        if (castHit.collider.gameObject.GetComponent<UnitStats>().Team != playerReference.GetComponent<Player>().PlayerColor)
                        {

                            SetTargetEnemy(castHit);
                        }
                    }
                    else if (hitObject.layer == LayerMask.NameToLayer("Building"))
                    {
                        if (castHit.collider.gameObject.GetComponent<Building>().Team != playerReference.GetComponent<Player>().PlayerColor)
                        {

                            SetTargetEnemy(castHit);
                        }
                    }
                    //not building, not enemy, so move each unit in unitsSelectedList to location
                    else if (hitObject.layer == LayerMask.NameToLayer("Ground") && unitsSelectedList.Count > 0)
                    {
                        MoveSelected(castHit.point);
                    }
                }
            }
        }
    }

    private void SetAttackMove(bool newAttackMove)
    {
        attackMove = newAttackMove;
        if (attackMove)
        {
            Cursor.SetCursor(attackCursor, Vector2.zero, CursorMode.Auto);
        }
        else
        {
            Cursor.SetCursor(defaultCursor, Vector2.zero, CursorMode.Auto);
        }
    }

    //methods to call in update
    private void SetTargetEnemy(RaycastHit castHit)
    {
        unitsSelectedList.RemoveAll(u => u == null);
        //get the enemy object you right clicked on
        GameObject target = castHit.transform.gameObject;

        if (target.gameObject.GetComponent<HealthSystem>() == null)
        {
            return;
        }

        //every unit in selected list sets target to the enemy you clicked on, remove ground marker from ground if active
        foreach (GameObject unit in unitsSelectedList)
        {
            if (unit.GetComponent<UnitAttackSystem>() && unit.GetComponent<UnitMovement>())
            {
                unit.GetComponent<UnitAttackSystem>().SetNewTarget(target);

                unit.GetComponent<UnitStats>().State.ChangeState(UnitState.Attacking);

                if (target.GetComponent<UnitStats>())
                {
                    target.GetComponent<UnitStats>().ToggleSelectionIndicatorRed();
                }
                else if (target.GetComponent<Building>())
                {
                    target.GetComponent<Building>().ToggleSelectionIndicatorRed();
                }
                if (groundMarker != null)
                {
                    groundMarker.SetActive(false);
                }
            }
        }
    }

    private void MoveSelected(Vector3 destination)
    {
        unitsSelectedList.RemoveAll(u => u == null);
        foreach (var unit in unitsSelectedList)
        {
            //can the unit move?
            if (unit.GetComponent<UnitMovement>())
            {
                //is the unit the same team as us?
                if (unit.GetComponent<UnitStats>().Team == playerReference.GetComponent<Player>().PlayerColor)
                {
                    //if unit has an attack system set the targetToAttack to nothing
                    if (unit.GetComponent<UnitAttackSystem>())
                    {
                        unit.GetComponent<UnitAttackSystem>().SetNewTarget(null);
                    }

                    //move the unit to destination
                    if (attackMove)
                    {
                        unit.GetComponent<UnitMovement>().AttackMoveUnit(destination);
                    }
                    else
                    {
                        unit.GetComponent<UnitMovement>().MoveUnit(destination);
                    }
                }
            }
        }
        groundMarker.transform.position = destination;
        groundMarker.SetActive(false);
        groundMarker.SetActive(true);
        SetAttackMove(false);
    }

    private bool AtleastOneOffensiveUnit(List<GameObject> unitsSelected)
    {
        unitsSelectedList.RemoveAll(u => u == null);
        foreach (GameObject unit in unitsSelectedList)
        {
            if (unit.GetComponent<UnitAttackSystem>())
            {
                return true;
            }
        }
        return false;
    }

    public void DeselectAll() 
    {
        if (!shiftHeld)
        {
            foreach (var unit in unitsSelectedList) {

                setSelectionIndicator(unit, false);
                ToggleUI(unit, false);
                ToggleHealthBar(unit, false);

                if (unit.GetComponent<UnitMovement>())
                {
                    EnableUnitMovement(unit, false);
                }
            }
            unitsSelectedList.Clear();
            groundMarker.SetActive(false);
        }
    }

    private void DragSelect()
    {
        if (!shiftHeld)
        {
            DeselectAll();
        }

        Rect rect = GetScreenRect(startPos, endPos);

        foreach (var unit in UnitStats.allSpawnedUnits) 
        {
            if (unit == null)
                continue;

            if (unit.GetComponent<UnitStats>().Team != playerReference.GetComponent<Player>().PlayerColor)
                continue;
            Vector3 screenPos = mainCamera.WorldToScreenPoint(unit.transform.position);
            if (rect.Contains(screenPos))
            {
                SelectUnit(unit, true);
            }
        }

        isDragging = false; // not dragging yet
    }
    void UpdateSelectionBox()
    {
        Vector2 size = endPos - startPos; 
        selectionBox.sizeDelta = new Vector2(Mathf.Abs(size.x), Mathf.Abs(size.y));
        selectionBox.anchoredPosition = startPos;
        selectionBox.pivot = new Vector2(
            size.x >= 0 ? 0 : 1,
            size.y >= 0 ? 0 : 1
        );
    }

    Rect GetScreenRect(Vector2 p1, Vector2 p2) 
    { 
        float xMin = Mathf.Min(p1.x, p2.x); 
        float yMin = Mathf.Min(p1.y, p2.y); 
        float width = Mathf.Abs(p2.x - p1.x); 
        float height = Mathf.Abs(p2.y - p1.y); 

        return new Rect(xMin, yMin, width, height); 
    }

    private void EnableUnitMovement(GameObject unit, bool canMove) 
    {
        unit.GetComponent<UnitMovement>().enabled = canMove;
    }

    //toggles selection indicator under units on and off
    private void setSelectionIndicator(GameObject unit, bool isVisible) 
    {
        //check if unit or building
        if (unit.GetComponent<UnitStats>())
        {
            unit.GetComponent<UnitStats>().ToggleSelectionIndicator(isVisible);
        }
        else if (unit.GetComponent<Building>())
        {
            unit.GetComponent<Building>().ToggleSelectionIndicator(isVisible);
        }
    }

    //toggles unit ui on and off
    private void ToggleUI(GameObject unit, bool isVisible)
    {
        //check if unit or building
        if (unit.GetComponent<UnitStats>())
        {
            unit.GetComponent<UnitStats>().ToggleUI(isVisible);
        }
        else if (unit.GetComponent<Building>())
        {
            unit.GetComponent<Building>().ToggleUI(isVisible);
        }
    }

    //toggles unit ui on and off
    private void ToggleHealthBar(GameObject unit, bool isVisible)
    {
        //check if unit or building
        if (unit.GetComponent<UnitHealthSystem>())
        {
            unit.GetComponent<UnitHealthSystem>().ToggleHealthBar(isVisible);
        }
    }

    private void SelectUnit(GameObject unit, bool selected) 
    {
        setSelectionIndicator(unit, selected);
        //if its a unit, enable movement
        //enable unit ui once they slot for it
        if (selected)
        {
            if (unit.GetComponent<UnitStats>())
            {
                //enable UI
                //only enable movement if unit team matches player team and unit has movment component
                if (unit.GetComponent<UnitStats>().Team == playerReference.GetComponent<Player>().PlayerColor && unit.GetComponent<UnitMovement>())
                {
                    EnableUnitMovement(unit, selected);
                }

            }
            unitsSelectedList.Add(unit);
            ToggleUI(unit, selected);
            ToggleHealthBar(unit, selected);
        }
        else
        {
            if (unitsSelectedList.Contains(unit))
            {
                unitsSelectedList.Remove(unit);
                ToggleUI(unit, selected);
                ToggleHealthBar(unit, selected);
            }
        }
    }
}
