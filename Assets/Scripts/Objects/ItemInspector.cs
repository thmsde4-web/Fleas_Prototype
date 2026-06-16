using UnityEngine;
using System.Collections.Generic;

public class ItemInspector : MonoBehaviour
{
    public ItemInstance currentInstance;

    [Header("Données de l'objet")]
    public ItemData itemData;

    [Header("Rotation")]
    public float rotationSensitivity = 0.5f;

    [Header("Objet inspecté (assigné dynamiquement)")]
    public Transform inspectedObject;

    private List<string> revealedTags = new List<string>();
    private InspectionUI inspectionUI;
    private bool isDragging = false;
    private Vector3 currentRotation = Vector3.zero;

void Start()
{
    inspectionUI = FindFirstObjectByType<InspectionUI>(FindObjectsInactive.Include);

}

void Update()
{

}
void InitVisibleTags()
{
    revealedTags.Clear();

    // Tags visibles de base
    if (itemData != null)
        foreach (string tag in itemData.visibleTags)
            revealedTags.Add(tag);

    // Tags déjà découverts sur cette instance (hidden tags via TagPoint)
    if (currentInstance != null)
        foreach (string tag in currentInstance.revealedTags)
            if (!revealedTags.Contains(tag))
                revealedTags.Add(tag);

    inspectionUI?.RefreshTags(revealedTags);

    if (inspectionUI != null && itemData != null)
        inspectionUI.itemNameText.text = itemData.itemName;

    // Anime les tags "en main" avec pop + délai
    if (itemData != null && itemData.inHandTags != null && itemData.inHandTags.Length > 0)
    {
        List<string> toAnimate = new List<string>();
        foreach (string tag in itemData.inHandTags)
            if (!revealedTags.Contains(tag))
                toAnimate.Add(tag);

        if (toAnimate.Count > 0)
            inspectionUI?.AnimateInHandTags(toAnimate, this);
    }
}

public void ResetAndInit()
{
    currentRotation = Vector3.zero;
    if (inspectedObject != null)
        inspectedObject.rotation = Quaternion.identity;
    InitVisibleTags();

    if (inspectionUI != null && itemData != null)
        inspectionUI.itemNameText.text = itemData.itemName;
}

    public void RevealSingleTag(string tag)
    {
        if (!revealedTags.Contains(tag))
        {
            revealedTags.Add(tag);
            inspectionUI?.RefreshTags(revealedTags);
        }
    }

    public List<string> GetRevealedTags() => revealedTags;
}