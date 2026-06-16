using UnityEngine;
using System.Collections.Generic;

public class TagManager : MonoBehaviour
{
    public static TagManager Instance { get; private set; }

    [Header("Demande active")]
    public ItemRequest activeRequest;

    // Log du joueur — tous les tags rencontrés
    private HashSet<string> knownTags = new HashSet<string>();

    // Inventaire — objets achetés ce jour
    private List<ItemData> inventory = new List<ItemData>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ── LOG ──────────────────────────────────────────────
    public void LearnTags(List<string> tags)
    {
        foreach (string tag in tags)
            knownTags.Add(tag.ToLower());
    }

    public bool KnowsTag(string tag) => knownTags.Contains(tag.ToLower());

    // ── INVENTAIRE ───────────────────────────────────────
    public void AddToInventory(ItemData item)
    {
        inventory.Add(item);
        Debug.Log($"[TagManager] Acheté : {item.itemName}");
    }

    public List<ItemData> GetInventory() => inventory;

    public void ClearInventory() => inventory.Clear();

    // ── VÉRIFICATION DEMANDE ─────────────────────────────
    public bool CheckRequest()
    {
        if (activeRequest == null) return false;

        int count = 0;
        foreach (ItemData item in inventory)
        {
            if (ItemHasTag(item, activeRequest.requiredTag))
                count++;
        }

        Debug.Log($"[TagManager] Match {count}/{activeRequest.quantity} pour #{activeRequest.requiredTag}");
        return count >= activeRequest.quantity;
    }

    bool ItemHasTag(ItemData item, string tag)
    {
        tag = tag.ToLower();
        foreach (string t in item.visibleTags)
            if (t.ToLower() == tag) return true;
        foreach (string t in item.hiddenTags)
            if (t.ToLower() == tag) return true;
        return false;
    }

    // ── DEBUG ────────────────────────────────────────────
    void OnGUI()
    {
        GUI.Label(new Rect(10, 35, 300, 25),
            $"Inventaire : {inventory.Count} objet(s)");

        if (activeRequest != null)
            GUI.Label(new Rect(10, 55, 300, 25),
                $"Demande : {activeRequest.quantity}x #{activeRequest.requiredTag}");
    }
}