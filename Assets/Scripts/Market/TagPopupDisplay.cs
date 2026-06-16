using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class TagPopupDisplay : MonoBehaviour
{
    [Header("Références")]
    public TagDatabase tagDatabase;
    public GameObject tagCapsulePrefab;
    public AudioClip popSound;

    [Header("Position")]
    public float heightAboveObject = 0.5f;
    public float capsuleScale = 0.005f;

    [Header("Timing")]
    public float popDelayFirst = 0.3f;
    private Canvas worldCanvas;
    private Transform layoutTransform;
    private AudioSource audioSource;
    private List<GameObject> spawnedCapsules = new List<GameObject>();
    private Coroutine popRoutine;
    private bool hasPoppedOnce = false;

    void Awake()
    {
        GameObject canvasObj = new GameObject("TagPopupCanvas");
        canvasObj.transform.SetParent(transform);

        // Calcule la hauteur depuis le collider de l'objet
        float objectHeight = 1f;
        BoxCollider col = GetComponent<BoxCollider>();
        if (col != null)
            objectHeight = col.size.y;

        canvasObj.transform.localPosition = new Vector3(0f, objectHeight + heightAboveObject, 0f);
        canvasObj.transform.localRotation = Quaternion.identity;
        canvasObj.transform.localScale = Vector3.one * capsuleScale;

        worldCanvas = canvasObj.AddComponent<Canvas>();
        worldCanvas.renderMode = RenderMode.WorldSpace;

        RectTransform rt = canvasObj.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(800, 100);

        GameObject layoutObj = new GameObject("Layout");
        layoutObj.transform.SetParent(canvasObj.transform, false);
        VerticalLayoutGroup layoutGroup = layoutObj.AddComponent<VerticalLayoutGroup>();
        layoutGroup.childAlignment = TextAnchor.LowerCenter;
        layoutGroup.spacing = 10f;
        layoutGroup.reverseArrangement = false;
        layoutGroup.childControlHeight = false;
        layoutGroup.childControlWidth = false;
        layoutGroup.childForceExpandHeight = false;
        layoutGroup.childForceExpandWidth = false;
        RectTransform layoutRt = layoutObj.GetComponent<RectTransform>();
        layoutRt.anchorMin = new Vector2(0.5f, 0f);
        layoutRt.anchorMax = new Vector2(0.5f, 0f);
        layoutRt.pivot = new Vector2(0.5f, 0f);
        layoutRt.sizeDelta = new Vector2(800, 1000);
        layoutRt.anchoredPosition = Vector2.zero;

        layoutTransform = layoutObj.transform;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;

        canvasObj.SetActive(false);
    }

    public void ShowTags(List<string> tags)
    {
        if (popRoutine != null) StopCoroutine(popRoutine);
        ClearCapsules();
        worldCanvas.gameObject.SetActive(true);
        popRoutine = StartCoroutine(PopTagsRoutine(tags));
    }

    public void HideTags()
    {
        if (popRoutine != null) StopCoroutine(popRoutine);
        ClearCapsules();
        if (worldCanvas != null)
            worldCanvas.gameObject.SetActive(false);
    }

    IEnumerator PopTagsRoutine(List<string> tags)
    {
        if (hasPoppedOnce)
        {
            // Affichage instantané, pas de séquence
            foreach (string tag in tags)
                SpawnCapsule(tag);
            yield break;
        }

        foreach (string tag in tags)
        {
            SpawnCapsule(tag);
            if (audioSource != null && popSound != null)
                audioSource.PlayOneShot(popSound);
            yield return new WaitForSeconds(popDelayFirst);
        }

        hasPoppedOnce = true;
    }

    void SpawnCapsule(string tag)
    {
        if (tagCapsulePrefab == null || layoutTransform == null) return;

        GameObject capsule = Instantiate(tagCapsulePrefab, layoutTransform);
        TextMeshProUGUI label = capsule.GetComponentInChildren<TextMeshProUGUI>();
        Image bg = capsule.GetComponent<Image>();

       if (label != null)
        {
            label.text = $"#{tag}";
            label.ForceMeshUpdate();
        }

        if (tagDatabase != null && bg != null)
        {
            TagCategory cat = tagDatabase.GetCategoryForTag(tag);
            bg.color = cat != null ? cat.color : new Color(0.5f, 0.5f, 0.5f);
        }

        spawnedCapsules.Add(capsule);

        LayoutRebuilder.ForceRebuildLayoutImmediate(capsule.GetComponent<RectTransform>());
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(layoutTransform.GetComponent<RectTransform>());
    }

    void ClearCapsules()
    {
        foreach (GameObject cap in spawnedCapsules)
            if (cap != null) Destroy(cap);
        spawnedCapsules.Clear();
    }
}