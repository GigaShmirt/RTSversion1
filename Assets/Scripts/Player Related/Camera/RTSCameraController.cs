using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class RTSCameraController : MonoBehaviour 
{
    public static RTSCameraController Instance { get; private set; }

    private MinimapUpdator minimap;

    [Header("General")]
    public Transform followTransform;
    Vector3 newPosition;
    Vector3 dragStartPosition;
    Vector3 dragCurrentPosition;
 
    [Header("Optional Functionality")]
    [SerializeField] bool moveWithKeyboad;
    [SerializeField] bool moveWithEdgeScrolling;
    [SerializeField] bool moveWithMouseDrag;
 
    [Header("Keyboard Movement")]
    [SerializeField] float fastSpeed = 0.05f;
    [SerializeField] float normalSpeed = 0.01f;
    [SerializeField] float movementSensitivity = 10f; // Hardcoded Sensitivity
    [SerializeField] float maxCamHeight = 3;
    [SerializeField] float minCamHeight = -10;
    float movementSpeed;
 
    [Header("Edge Scrolling Movement")]
    [SerializeField] float edgeSize = 50f;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        newPosition = transform.position;
 
        movementSpeed = normalSpeed;
    }

    private void Update()
    {
        HandleCameraMovement();
 
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            followTransform = null;
        }
    }

    void LateUpdate()
    {
        // Clamp the Y position between minHeight and maxHeight
        newPosition.y = Mathf.Clamp(newPosition.y, minCamHeight, maxCamHeight);

        // Apply the new position
        transform.position = newPosition;
    }

    public void HandleMinimapLeftClickMovement(Vector3 minimapPos)
    {
        // Step 1: compute current camera offset
        Vector3 offset = transform.position - newPosition;

        // Step 2: move the camera target to the clicked world position
        newPosition = new Vector3(minimapPos.x, newPosition.y, minimapPos.z);

        // Step 3: reapply the offset so the camera stays behind the target
        newPosition += offset;
    }

    public void HandleMinimapRightClickMovement(Vector3 minimapPos)
    {
        // Step 1: compute current camera offset
        Vector3 offset = transform.position - newPosition;

        // Step 2: move the camera target to the clicked world position
        newPosition = new Vector3(minimapPos.x, newPosition.y, minimapPos.z);

        // Step 3: reapply the offset so the camera stays behind the target
        newPosition += offset;
    }


    void HandleCameraMovement()
    {
        // Mouse Drag
        if (moveWithMouseDrag)
        {
            HandleMouseDragInput();
        }
 
        // Keyboard Control
        if (moveWithKeyboad)
        {
            if (Input.GetKey(KeyCode.LeftCommand))
            {
                movementSpeed = fastSpeed;
            }
            else
            {
                movementSpeed = normalSpeed;
            }
 
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                newPosition += (transform.forward * movementSpeed);
            }
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                newPosition += (transform.forward * -movementSpeed);
            }
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                newPosition += (transform.right * movementSpeed);
            }
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                newPosition += (transform.right * -movementSpeed);
            }
        }
 
        // Edge Scrolling
        if (moveWithEdgeScrolling)
        {
 
            // Move Right
            if (Input.mousePosition.x > Screen.width - edgeSize)
            {
                newPosition += (transform.right * movementSpeed);
            }
 
            // Move Left
            else if (Input.mousePosition.x < edgeSize)
            {
                newPosition += (transform.right * -movementSpeed);
            }
 
            // Move Up
            else if (Input.mousePosition.y > Screen.height - edgeSize)
            {
                newPosition += (transform.forward * movementSpeed);
            }
 
            // Move Down
            else if (Input.mousePosition.y < edgeSize)
            {
                newPosition += (transform.forward * -movementSpeed);
            }
        }

        HandleCameraZoom();
 
        transform.position = Vector3.Lerp(transform.position, newPosition, Time.deltaTime * movementSensitivity);
 
        Cursor.lockState = CursorLockMode.Confined; // If we have an extra monitor we don't want to exit screen bounds
    }

    private void HandleMouseDragInput()
    {
        if (Input.GetMouseButtonDown(2) && EventSystem.current.IsPointerOverGameObject() == false)
        {
            Plane plane = new Plane(Vector3.up, Vector3.zero);
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
 
            float entry;
 
            if (plane.Raycast(ray, out entry))
            {
                dragStartPosition = ray.GetPoint(entry);
            }
        }
        if (Input.GetMouseButton(2) && EventSystem.current.IsPointerOverGameObject() == false)
        {
            Plane plane = new Plane(Vector3.up, Vector3.zero);
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
 
            float entry;
 
            if (plane.Raycast(ray, out entry))
            {
                dragCurrentPosition = ray.GetPoint(entry);
 
                newPosition = transform.position + dragStartPosition - dragCurrentPosition;
            }
        }
    }

    private void HandleCameraZoom()
    {
        if (Input.mouseScrollDelta.y < 0)
        {
            if(transform.position.y < maxCamHeight)
            {
                newPosition += (transform.up);
                newPosition -= (transform.forward);
            }
        }

        if (Input.mouseScrollDelta.y > 0)
        {
            if(transform.position.y > minCamHeight)
            {
                newPosition -= (transform.up);
                newPosition += (transform.forward);
            }
        }
    }
}