using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class InspectionUI : MonoBehaviour
{
    [Header("Références")]
    public ItemInspector inspector;
    public TextMeshProUGUI newTagText;
    public TextMeshProUGUI itemNameText;

    [Header("Tags")]
    public TagDatabase tagDatabase;
    public Transform tagsContainer;
    public GameObject tagCapsulePrefab;
    public AudioClip popSound;
    public float inHandTagDelay = 0.4f;

    private AudioSource audioSource;

    private float newTagTimer = 0f;
    private float newTagDuration = 2f;
    private List<GameObject> spawnedCapsules = new List<GameObject>();

    void Start()
    {
        if (inspector != null)
        {
            if (itemNameText != null)
                itemNameText.text = inspector.itemData?.itemName ?? "";
        }
        if (newTagText != null)
            newTagText.gameObject.SetActive(false);

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }
    void Update()
    {
        if (newTagTimer > 0f)
        {
            newTagTimer -= Time.deltaTime;
            if (newTagTimer <= 0f)
                newTagText.gameObject.SetActive(false);
        }
    }
  public void RefreshTags(List<string> tags)
{
    foreach (GameObject cap in spawnedCapsules)
        if (cap != null) Destroy(cap);
    spawnedCapsules.Clear();

    if (tagCapsulePrefab == null || tagsContainer == null) return;

    foreach (string tag in tags)
    {
        GameObject capsule = Instantiate(tagCapsulePrefab, tagsContainer);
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
    }

    Canvas.ForceUpdateCanvases();
    LayoutRebuilder.ForceRebuildLayoutImmediate(tagsContainer.GetComponent<RectTransform>());
}
    

    public void OnTagRevealed(string tag)
    {
        if (newTagText == null) return;
        newTagText.gameObject.SetActive(true);
        newTagText.text = $"✦ #{tag} découvert !";
        newTagTimer = newTagDuration;

        if (audioSource != null && popSound != null)
            audioSource.PlayOneShot(popSound);
    }

    public void AnimateInHandTags(List<string> tags, ItemInspector inspector)
    {
        StartCoroutine(AnimateInHandTagsRoutine(tags, inspector));
    }

    IEnumerator AnimateInHandTagsRoutine(List<string> tags, ItemInspector inspector)
    {
        foreach (string tag in tags)
        {
            inspector.RevealSingleTag(tag);

            if (audioSource != null && popSound != null)
                audioSource.PlayOneShot(popSound);

            yield return new WaitForSeconds(inHandTagDelay);
        }
    }

}