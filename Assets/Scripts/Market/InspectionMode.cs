using UnityEngine;
using UnityEngine.Rendering;

public class InspectionMode : MonoBehaviour
{
    public static InspectionMode Instance { get; private set; }

    [Header("État")]
    public bool isInspecting = false;

    [Header("Références scène")]
    public GameObject navigationCanvas;
    public GameObject inspectionCanvas;

    [Header("Post Processing")]
    public Volume dofVolume;

    [Header("Inspection")]
    public ItemInspector itemInspector;
    public InspectionUI inspectionUI;
    public float inspectionDistance = 3f;

    private GameObject currentInspectedObject;
    private bool isEntering = false;
    private Vector3 lastMousePosition;
    private ItemInstance currentItemInstance;
    private StallGrid currentStallGrid;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        SetMarketMode();
    }

    void Update()
    {
        if (isInspecting && itemInspector != null &&
            itemInspector.inspectedObject != null)
        {
            if (Input.GetMouseButtonDown(0))
                lastMousePosition = Input.mousePosition;

            if (Input.GetMouseButton(0))
            {
                Vector3 delta = Input.mousePosition - lastMousePosition;
                lastMousePosition = Input.mousePosition;

                float deltaX = delta.x * itemInspector.rotationSensitivity;
                float deltaY = delta.y * itemInspector.rotationSensitivity;

                itemInspector.inspectedObject.Rotate(Vector3.up, -deltaX, Space.World);
                itemInspector.inspectedObject.Rotate(Vector3.right, deltaY, Space.World);
            }
        }

        if (isInspecting || isEntering) return;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                ItemObject itemObj = hit.transform.GetComponentInParent<ItemObject>();
                if (itemObj != null && itemObj.itemInstance != null)
                {
                    isEntering = true;
                    currentStallGrid = itemObj.GetComponentInParent<StallGrid>();
                    EnterInspection(itemObj.itemInstance);
                }
            }
        }
    }

    public void EnterInspection(ItemInstance instance)
    {
        if (instance == null || instance.itemData == null) return;

        currentItemInstance = instance;
        instance.state = ItemState.InHand;

        if (currentStallGrid != null)
            currentStallGrid.HideItem(instance.uniqueID);

        isInspecting = true;
        if (dofVolume != null) dofVolume.enabled = true;

        navigationCanvas.SetActive(false);
        inspectionCanvas.SetActive(true);

        if (currentInspectedObject != null)
            Destroy(currentInspectedObject);

        Vector3 spawnPos = Camera.main.transform.position
            + Camera.main.transform.forward * inspectionDistance;

        currentInspectedObject = new GameObject("InspectedItem");
        currentInspectedObject.transform.SetPositionAndRotation(
            spawnPos, Quaternion.identity);

        foreach (Transform child in instance.itemData.prefab.transform)
        {
            GameObject childClone = Instantiate(
                child.gameObject,
                currentInspectedObject.transform);
            childClone.transform.localPosition = Vector3.zero;
            childClone.transform.localRotation = Quaternion.Euler(
                instance.itemData.inspectionRotation);
            childClone.transform.localScale = child.localScale;
        }

        itemInspector.itemData = instance.itemData;
        itemInspector.currentInstance = instance;
        itemInspector.inspectedObject = currentInspectedObject.transform;
        itemInspector.ResetAndInit();

        TagRevealSystem tagReveal = FindFirstObjectByType<TagRevealSystem>();
        tagReveal?.SetTagPoints(currentInspectedObject.transform, instance);

        PurchaseUI purchaseUI = FindFirstObjectByType<PurchaseUI>();
        purchaseUI?.SetupItem(instance.itemData, instance);

        isEntering = false;
        lastMousePosition = Input.mousePosition;
    }

    public void ExitInspection(bool itemKept)
    {
        if (currentItemInstance != null)
        {
            if (!itemKept)
            {
                currentItemInstance.state = ItemState.OnStall;
                if (currentStallGrid != null)
                {
                    GameObject obj;
                    if (currentStallGrid.instanceIDToObject.TryGetValue(
                        currentItemInstance.uniqueID, out obj))
                        obj.SetActive(true);
                }
            }
        }

        isInspecting = false;
        isEntering = false;

        if (dofVolume != null) dofVolume.enabled = false;

        if (currentInspectedObject != null)
        {
            Destroy(currentInspectedObject);
            currentInspectedObject = null;
        }

        itemInspector.inspectedObject = null;
        currentItemInstance = null;
        currentStallGrid = null;
        SetMarketMode();

        // Reset tous les hovers des stands
        StallGrid[] stalls = FindObjectsByType<StallGrid>(FindObjectsSortMode.None);
        foreach (StallGrid stall in stalls)
        {
            HoverGrid hg = stall.GetComponent<HoverGrid>();
            hg?.ResetAllHovers();
        }
    }

    void SetMarketMode()
    {
        navigationCanvas.SetActive(true);
        inspectionCanvas.SetActive(false);
        if (dofVolume != null) dofVolume.enabled = false;
        
    }
    
}