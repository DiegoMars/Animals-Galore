using UnityEngine;
using UnityEngine.EventSystems;
 
public class UnitSelectionBox : MonoBehaviour
{
    Camera myCam;
 
    [SerializeField] RectTransform boxVisual;
    [SerializeField] private float minDragDistance = 10f;
    private Canvas canvas;
    private bool mouseHeld;
    private bool isDragging;
 
    Rect selectionBox;
 
    Vector2 startPosition;
    Vector2 endPosition;
 
    private void Start()
    {
        canvas = GetComponent<Canvas>();
        myCam = Camera.main;
        startPosition = Vector2.zero;
        endPosition = Vector2.zero;
        DrawVisual();
    }
 
    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
        {
            startPosition = Input.mousePosition;
            selectionBox = new Rect();
            mouseHeld = true;
        }

        if (!mouseHeld)
            return;

        if (Input.GetMouseButton(0))
        {
            if (Vector2.Distance(startPosition, Input.mousePosition) > minDragDistance)
                isDragging = true;

            if (isDragging)
            {
                endPosition = Input.mousePosition;
                DrawVisual();
                DrawSelection();
                SelectionManager.Instance.DeselectAll();
                SelectUnits();
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            mouseHeld = false;
            isDragging = false;
            startPosition = Vector2.zero;
            endPosition = Vector2.zero;
            DrawVisual();
        }
    }
 
    void DrawVisual()
    {
        // Calculate the starting and ending positions of the selection box.
        Vector2 boxStart = startPosition;
        Vector2 boxEnd = endPosition;
 
        // Calculate the center of the selection box.
        Vector2 boxCenter = (boxStart + boxEnd) / 2;
 
        // Set the position of the visual selection box based on its center.
        boxVisual.position = boxCenter;
 
        // Calculate the size of the selection box in both width and height.
        Vector2 boxSize = new Vector2(Mathf.Abs(boxStart.x - boxEnd.x), Mathf.Abs(boxStart.y - boxEnd.y));
 
        // Set the size of the visual selection box based on its calculated size.
        boxVisual.sizeDelta = boxSize/canvas.scaleFactor;
    }
 
    void DrawSelection()
    {
        if (Input.mousePosition.x < startPosition.x)
        {
            selectionBox.xMin = Input.mousePosition.x;
            selectionBox.xMax = startPosition.x;
        }
        else
        {
            selectionBox.xMin = startPosition.x;
            selectionBox.xMax = Input.mousePosition.x;
        }
 
 
        if (Input.mousePosition.y < startPosition.y)
        {
            selectionBox.yMin = Input.mousePosition.y;
            selectionBox.yMax = startPosition.y;
        }
        else
        {
            selectionBox.yMin = startPosition.y;
            selectionBox.yMax = Input.mousePosition.y;
        }
    }
 
    void SelectUnits()
    {
        foreach (var unit in SelectionManager.Instance.allUnitsList)
        {
            if (selectionBox.Contains(myCam.WorldToScreenPoint(unit.transform.position)))
            {
                SelectionManager.Instance.DragSelect(unit);
            }
        }
    }
}