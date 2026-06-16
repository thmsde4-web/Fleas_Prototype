using UnityEngine;
using System.Collections.Generic;

public class HoverGrid : MonoBehaviour
{
    [Header("Grille")]
    public int columns = 5;
    public int rows = 3;
    public float cellSize = 1.1f;
    public float offsetX = 0.5f;
    public float offsetZ = 0.5f;
    public float detectionHeight = 1f;

    private Dictionary<Vector2Int, ItemObject> cellItems = 
        new Dictionary<Vector2Int, ItemObject>();
    private ItemObject currentHovered = null;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    public void RegisterItem(ItemObject item, int col, int row)
    {
        cellItems[new Vector2Int(col, row)] = item;
    }

    public void UnregisterAll()
    {
        cellItems.Clear();
        currentHovered = null;
    }

    void Update()
    {
        if (InspectionMode.Instance != null && 
            InspectionMode.Instance.isInspecting) return;

        // Raycast sur un plan horizontal au niveau Y:0
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0f, detectionHeight, 0f));

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 worldPos = ray.GetPoint(distance);

            // Convertit en coordonnées de grille
            Vector2Int cell = WorldToCell(worldPos);
            ItemObject hovered = null;

            if (cellItems.ContainsKey(cell))
                hovered = cellItems[cell];

            Debug.Log($"[HoverGrid] cell: {cell} — hovered: {hovered?.itemData?.itemName} — cellItems count: {cellItems.Count}");


            // Change le hover si nécessaire
            if (hovered != currentHovered)
            {
                if (currentHovered != null)
                    currentHovered.OnHoverExit();

                currentHovered = hovered;

                if (currentHovered != null)
                    currentHovered.OnHoverEnter();
            }
        }
    }

    Vector2Int WorldToCell(Vector3 worldPos)
    {
        float startX = transform.position.x - (columns - 1) * cellSize / 2f + offsetX;
        float startZ = transform.position.z - (rows - 1) * cellSize / 2f + offsetZ;

        int col = Mathf.RoundToInt((worldPos.x - startX) / cellSize);
        int row = Mathf.RoundToInt((worldPos.z - startZ) / cellSize);

        return new Vector2Int(col, row);
    }

    public void ResetAllHovers()
    {
        foreach (ItemObject item in cellItems.Values)
            if (item != null) item.ForceReset();
        currentHovered = null;
    }
}