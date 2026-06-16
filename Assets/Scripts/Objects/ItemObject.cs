using UnityEngine;
using System.Collections.Generic;
public class ItemObject : MonoBehaviour
{
    [Header("Données")]
    public ItemData itemData;
    public ItemInstance itemInstance;

    [Header("Hover")]
    public float hoverHeight = 0.3f;
    public float hoverTilt = 12f;
    public float hoverSpeed = 8f;

    private Vector3 basePosition;
    private Quaternion baseRotation;
    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private float randomTilt;
    private TagPopupDisplay tagPopup;

    private bool hoverEnabled = false;
    private float hoverEnableTimer = 0f;
    private float hoverEnableDelay = 0.2f;

    void Start()
    {
        basePosition = transform.position;
        baseRotation = transform.rotation;
        targetPosition = basePosition;
        targetRotation = baseRotation;
        randomTilt = Random.Range(-hoverTilt, hoverTilt);
        hoverEnabled = true;

        tagPopup = GetComponent<TagPopupDisplay>();
    }

    List<string> GetKnownTags()
    {
        List<string> tags = new List<string>();

        if (itemData != null)
            foreach (string tag in itemData.visibleTags)
                tags.Add(tag);

        if (itemInstance != null)
            foreach (string tag in itemInstance.revealedTags)
                if (!tags.Contains(tag))
                    tags.Add(tag);

        return tags;
    }

    void Update()
    {
        // Délai de réactivation après inspection
        if (!hoverEnabled)
        {
            hoverEnableTimer -= Time.deltaTime;
            if (hoverEnableTimer <= 0f)
                hoverEnabled = true;
        }

        // Lerp fluide vers la cible
        transform.position = Vector3.Lerp(
            transform.position, targetPosition, Time.deltaTime * hoverSpeed);
        transform.rotation = Quaternion.Lerp(
            transform.rotation, targetRotation, Time.deltaTime * hoverSpeed);

            
    }
    public void OnHoverEnter()
    {
        if (!hoverEnabled) return;
        targetPosition = basePosition + Vector3.up * hoverHeight;
        targetRotation = Quaternion.Euler(
            baseRotation.eulerAngles.x,
            baseRotation.eulerAngles.y,
            baseRotation.eulerAngles.z + randomTilt);

        tagPopup?.ShowTags(GetKnownTags());
    }
    public void OnHoverExit()
    {
        targetPosition = basePosition;
        targetRotation = baseRotation;
        tagPopup?.HideTags();
    }

    public void ForceReset()
    {
        targetPosition = basePosition;
        targetRotation = baseRotation;
        hoverEnabled = false;
        hoverEnableTimer = hoverEnableDelay;
        tagPopup?.HideTags();
    }
}