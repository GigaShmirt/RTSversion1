using UnityEngine;
using System.Collections;
using UnityEngine.UIElements;

public class MinimapCameraSquare : MonoBehaviour
{
    Camera mainCamera;
    MinimapUpdator minimap;

    VisualElement minimapRoot;
    VisualElement cameraSquareContainer;

    VisualElement edgeTop;
    VisualElement edgeRight;
    VisualElement edgeBottom;
    VisualElement edgeLeft;

    private void Start()
    {
        var uiDoc = GetComponent<UIDocument>();

        minimap = MinimapUpdator.Instance;
        mainCamera = Camera.main;

        minimapRoot = uiDoc.rootVisualElement.Q<VisualElement>("MinimapRoot");
        cameraSquareContainer = uiDoc.rootVisualElement.Q<VisualElement>("CameraSquareContainer");

        edgeTop = uiDoc.rootVisualElement.Q<VisualElement>("EdgeTop");
        edgeRight = uiDoc.rootVisualElement.Q<VisualElement>("EdgeRight");
        edgeBottom = uiDoc.rootVisualElement.Q<VisualElement>("EdgeBottom");
        edgeLeft = uiDoc.rootVisualElement.Q<VisualElement>("EdgeLeft");

        StartCoroutine(WaitForMinimap());
    }

    private IEnumerator WaitForMinimap()
    {
        while (minimap.mapWidth == 0)
            yield return null;
    }

    private void Update()
    {
        if (minimap.mapWidth == 0)
            return;

        UpdateCameraSquare();
    }

    private void UpdateCameraSquare()
    {
        Vector3 bl = ViewportToGround(mainCamera, new Vector3(0, 0));
        Vector3 br = ViewportToGround(mainCamera, new Vector3(1, 0));
        Vector3 tl = ViewportToGround(mainCamera, new Vector3(0, 1));
        Vector3 tr = ViewportToGround(mainCamera, new Vector3(1, 1));

        Vector2 mmBL = minimap.WorldToMinimap(bl);
        Vector2 mmBR = minimap.WorldToMinimap(br);
        Vector2 mmTL = minimap.WorldToMinimap(tl);
        Vector2 mmTR = minimap.WorldToMinimap(tr);

        //fixes offset mistake but may break on resolution changes?
        mmBR.x += 1;
        mmTR.x += 1;

        SetLine(edgeTop, mmTL, mmTR);
        SetLine(edgeRight, mmTR, mmBR);
        SetLine(edgeBottom, mmBR, mmBL); 
        SetLine(edgeLeft, mmTL, mmBL);

        mmTL.x = minimap.mapWidth - mmTL.x;
        mmTR.x = minimap.mapWidth - mmTR.x;
        mmBL.x = minimap.mapWidth - mmBL.x;
        mmBR.x = minimap.mapWidth - mmBR.x;
    }

    Vector3 ViewportToGround(Camera cam, Vector3 viewportPos)
    {
        Ray ray = cam.ViewportPointToRay(viewportPos);
        Plane ground = new Plane(Vector3.up, Vector3.zero);
        ground.Raycast(ray, out float enter);
        return ray.GetPoint(enter);
    }

    void SetLine(VisualElement line, Vector2 a, Vector2 b)
    {
        float length = Vector2.Distance(a, b);
        float angle = Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg;

        float x = Mathf.Round(a.x);
        float y = Mathf.Round(a.y);

        line.style.left = x;
        line.style.top = y;
        line.style.width = length;
        line.style.rotate = new Rotate(new Angle(angle));
    }
}
