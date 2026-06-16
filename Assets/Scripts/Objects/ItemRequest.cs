using UnityEngine;

[CreateAssetMenu(fileName = "NewRequest", menuName = "Chineur/ItemRequest")]
public class ItemRequest : ScriptableObject
{
    [Header("Demande")]
    public string requesterName;
    public string dialogueLine;   // "Trouve-moi 2 bols pour la soupe !"

    [Header("Condition")]
    public string requiredTag;    // "bol"
    public int quantity = 1;

    [Header("Budget")]
    public float budget = 20f;
}