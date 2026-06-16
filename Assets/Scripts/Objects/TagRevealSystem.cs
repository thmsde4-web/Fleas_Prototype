using UnityEngine;
using System.Collections.Generic;

public class TagRevealSystem : MonoBehaviour
{
    [Header("Zone de focus")]
    public float focusRadius = 0.15f;
    public float focusDuration = 0.5f;

    [Header("Références")]
    public ItemInspector itemInspector;
    public InspectionUI inspectionUI;

    private ItemInstance currentInstance;
    private List<TagPoint> activeTagPoints = new List<TagPoint>();
    private Camera cam;
    private Dictionary<TagPoint, float> focusTimers = new Dictionary<TagPoint, float>();
    private float startDelay = 1f;
    private float startTimer = 0f;
    private bool isReady = false;

    void Start()
    {
        cam = Camera.main;
    }

    public void SetTagPoints(Transform inspectedObject, ItemInstance instance = null)
    {
        currentInstance = instance;
        activeTagPoints.Clear();
        focusTimers.Clear();
        isReady = false;
        startTimer = 0f;

        if (inspectedObject == null) return;

        TagPoint[] points = inspectedObject.GetComponentsInChildren<TagPoint>(true);
        foreach (TagPoint tp in points)
        {
            bool alreadyRevealed = false;
            if (currentInstance != null)
                foreach (string t in currentInstance.revealedTags)
                    if (t == tp.tagToReveal)
                        alreadyRevealed = true;

            if (alreadyRevealed)
            {
                tp.gameObject.SetActive(false);
            }
            else
            {
                activeTagPoints.Add(tp);
                focusTimers[tp] = 0f;
                tp.ActivateGlow();
            }
        }
    }

    void Update()
    {
        if (activeTagPoints.Count == 0) return;

        if (!isReady)
        {
            startTimer += Time.deltaTime;
            if (startTimer >= startDelay)
                isReady = true;
            return;
        }

        Vector2 screenCenter = new Vector2(0.5f, 0.5f);

        foreach (TagPoint tp in new List<TagPoint>(activeTagPoints))
        {
            if (tp == null || tp.IsRevealed) continue;

            Vector3 viewportPos = cam.WorldToViewportPoint(tp.transform.position);
            if (viewportPos.z <= 0f) continue;

            float dist = Vector2.Distance(
                new Vector2(viewportPos.x, viewportPos.y),
                screenCenter);

            bool inFocusZone = dist <= focusRadius;
            bool isVisible = inFocusZone && IsPointVisible(tp.transform.position);

            if (isVisible)
            {
                focusTimers[tp] += Time.deltaTime;
                if (focusTimers[tp] >= focusDuration)
                    RevealTag(tp);
            }
            else
            {
                focusTimers[tp] = 0f;
            }
        }
    }

    bool IsPointVisible(Vector3 worldPos)
    {
        Vector3 dirToPoint = worldPos - cam.transform.position;
        float distance = dirToPoint.magnitude;

        if (Physics.Raycast(cam.transform.position, dirToPoint.normalized,
            out RaycastHit hit, distance))
        {
            if (hit.distance < distance - 0.05f)
                return false;
        }
        return true;
    }

    void RevealTag(TagPoint tp)
    {
        tp.Reveal();
        activeTagPoints.Remove(tp);
        focusTimers.Remove(tp);

        itemInspector?.RevealSingleTag(tp.tagToReveal);
        inspectionUI?.OnTagRevealed(tp.tagToReveal);

        if (currentInstance != null)
        {
            List<string> revealed = new List<string>(currentInstance.revealedTags);
            if (!revealed.Contains(tp.tagToReveal))
            {
                revealed.Add(tp.tagToReveal);
                currentInstance.revealedTags = revealed.ToArray();
            }
        }
    }

    void OnDrawGizmos()
    {
        if (cam == null) cam = Camera.main;
        if (cam == null) return;

        float depth = 3f;
        Vector3 center = cam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, depth));

        Gizmos.color = new Color(1f, 1f, 0f, 0.5f);
        DrawCircle(center, cam.transform.right, cam.transform.up, focusRadius * depth * 1.8f);
    }

    void DrawCircle(Vector3 center, Vector3 right, Vector3 up, float radius)
    {
        int segments = 32;
        Vector3 prev = center + right * radius;
        for (int i = 1; i <= segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;
            Vector3 next = center
                + right * Mathf.Cos(angle) * radius
                + up * Mathf.Sin(angle) * radius;
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }
}