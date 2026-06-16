using UnityEngine;
using System.Collections.Generic;

public class StallGrid : MonoBehaviour
{
    [Header("Stand")]
    public StandData standData;

    [Header("Grille")]
    public int columns = 5;
    public int rows = 3;
    public float cellSize = 1.1f;

    [Header("Visuel")]
    public GameObject itemPrefab;

    [Header("Tags Popup")]
    public TagDatabase tagDatabase;
    public GameObject tagCapsulePrefab;
    public AudioClip popSound;

    private List<GameObject> spawnedObjects = new List<GameObject>();
    public Dictionary<string, GameObject> instanceIDToObject = 
    new Dictionary<string, GameObject>();
    private ItemInspector inspector;
    private HoverGrid hoverGrid;

void Start()
{
    inspector = FindFirstObjectByType<ItemInspector>();
    hoverGrid = GetComponent<HoverGrid>();
    if (hoverGrid == null) hoverGrid = gameObject.AddComponent<HoverGrid>();
    hoverGrid.columns = columns;
    hoverGrid.rows = rows;
    hoverGrid.cellSize = cellSize;
    ResetAllStates();
    SpawnItems();
    SpawnDecor();
}

void SpawnDecor()
{
    if (standData == null || standData.decorPrefab == null) return;
    Vector3 pos = transform.position + standData.decorOffset;
    Instantiate(standData.decorPrefab, pos, Quaternion.identity, transform);
}

void ResetAllStates()
{
    if (standData == null) return;
    foreach (ItemInstance item in standData.vendorInventory)
    {
        item.state = ItemState.OnStall;
        item.revealedTags = new string[0];
    }
}


    void SpawnItems()
    {
        ClearItems();
        if (standData == null) return;

        List<ItemInstance> displayItems = standData.GetDisplayItems();

// Génère les positions disponibles sur la grille avec leur cellule (col,row)

            // Génère les positions disponibles sur la grille avec leur cellule (col,row)
        List<Vector3> availablePositions = new List<Vector3>();
        List<Vector2Int> availableCells = new List<Vector2Int>();
        float startX = -(columns - 1) * cellSize / 2f;
        float startZ = -(rows - 1) * cellSize / 2f;
        for (int row = 0; row < rows; row++)
                {
        for (int col = 0; col < columns; col++)
                    {
        Vector3 pos = transform.position + new Vector3(
        startX + col * cellSize + 0.5f,
        0f,
        startZ + row * cellSize + 0.5f);
        availablePositions.Add(pos);
        availableCells.Add(new Vector2Int(col, row));
                    }
                }
        // Mélange les positions et cellules ensemble
        for (int i = availablePositions.Count - 1; i > 0; i--)
                {
        int j = Random.Range(0, i + 1);
        Vector3 tempPos = availablePositions[i];
        availablePositions[i] = availablePositions[j];
        availablePositions[j] = tempPos;

        Vector2Int tempCell = availableCells[i];
        availableCells[i] = availableCells[j];
        availableCells[j] = tempCell;
                }

        // Place les objets
        for (int i = 0; i < displayItems.Count && i < availablePositions.Count; i++)
        {
            ItemInstance instance = displayItems[i];
            if (instance.itemData == null) continue;

            GameObject prefabToUse = instance.itemData.prefab != null ? 
                instance.itemData.prefab : itemPrefab;

            GameObject obj = Instantiate(
                prefabToUse, 
                availablePositions[i], 
                Quaternion.identity, 
                transform);

            obj.name = instance.itemData.itemName;
            obj.transform.localScale = Vector3.one;

            // Collider logique
            BoxCollider gridCol = obj.GetComponent<BoxCollider>();
            if (gridCol == null) gridCol = obj.AddComponent<BoxCollider>();
            gridCol.size = new Vector3(
                instance.itemData.gridSize.x,
                instance.itemData.gridSize.y,
                instance.itemData.gridSize.z);
            gridCol.center = new Vector3(
                instance.itemData.gridSize.x / 2f,
                instance.itemData.gridSize.y / 2f,
                instance.itemData.gridSize.z / 2f);

            // Ajoute ItemObject avec référence à l'instance
           ItemObject itemObj = obj.AddComponent<ItemObject>();
            itemObj.itemData = instance.itemData;
            itemObj.itemInstance = instance;

            TagPopupDisplay tagPopup = obj.AddComponent<TagPopupDisplay>();
            tagPopup.tagDatabase = tagDatabase;
            tagPopup.tagCapsulePrefab = tagCapsulePrefab;
            tagPopup.popSound = popSound;

            spawnedObjects.Add(obj);
            hoverGrid.RegisterItem(itemObj, availableCells[i].x, availableCells[i].y);
            instanceIDToObject[instance.uniqueID] = obj;
        }
    }

    void ClearItems()
    {
        foreach (GameObject obj in spawnedObjects)
            if (obj != null) Destroy(obj);
        spawnedObjects.Clear();
        instanceIDToObject.Clear();
    }

    // Cache l'objet sur la grille sans le détruire
    public void HideItem(string uniqueID)
    {
        if (instanceIDToObject.ContainsKey(uniqueID))
            instanceIDToObject[uniqueID].SetActive(false);
    }

    // Détruit l'objet sur la grille définitivement
    public void RemoveItem(string uniqueID)
    {
        if (instanceIDToObject.ContainsKey(uniqueID))
        {
            Destroy(instanceIDToObject[uniqueID]);
            instanceIDToObject.Remove(uniqueID);
        }
    }

    public void Show() => gameObject.SetActive(true);
    public void Hide() => gameObject.SetActive(false);
}