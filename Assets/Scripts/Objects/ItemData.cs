using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Chineur/Item")]
public class ItemData : ScriptableObject
{
    [Header("Identité")]
    public string itemName;
    public string description;

    [Header("Économie")]
    public float basePrice;

  [Header("Tags")]
public string[] visibleTags;    // visibles sur la grille + en main
public string[] inHandTags;     // révélés en main, animés avec délai
public string[] hiddenTags;     // legacy — non utilisé (TagPoints à la place)

    [Header("Dimensions (en cases)")]
    public Vector3Int gridSize = new Vector3Int(1, 1, 1);

    [Header("Visuel")]
    public GameObject prefab;
    public Vector3 inspectionRotation; // rotation d'origine du mesh enfant
}