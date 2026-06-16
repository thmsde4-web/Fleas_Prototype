using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewStand", menuName = "Chineur/StandData")]
public class StandData : ScriptableObject
{
    [Header("Vendeur")]
    public string vendorName;

    [Header("Inventaire")]
    public List<ItemInstance> vendorInventory = new List<ItemInstance>();
    
    [Header("Grille")]
    public int maxItemsOnDisplay = 8;

    [Header("Décor")]
    public GameObject decorPrefab;
    public Vector3 decorOffset = Vector3.zero;

    public List<ItemInstance> GetDisplayItems()
    {
        // Filtre uniquement les objets disponibles sur le stand
        List<ItemInstance> available = new List<ItemInstance>();
        foreach (ItemInstance item in vendorInventory)
            if (item.state == ItemState.OnStall)
                available.Add(item);

        // Mélange aléatoire
        for (int i = available.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            ItemInstance temp = available[i];
            available[i] = available[j];
            available[j] = temp;
        }

        // Retourne au maximum maxItemsOnDisplay objets
        int count = Mathf.Min(maxItemsOnDisplay, available.Count);
        return available.GetRange(0, count);
    }
}