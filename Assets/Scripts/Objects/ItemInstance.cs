using UnityEngine;
using System;

[Serializable]
public class ItemInstance
{
    [Header("Identité")]
    public string uniqueID;
    public ItemData itemData;

    [Header("État")]
    public ItemState state = ItemState.OnStall;

    [Header("Tags découverts")]
    public string[] revealedTags = new string[0];
}

public enum ItemState
{
    OnStall,      // sur la grille
    InHand,       // en cours d'inspection
    InInventory,  // acheté par le joueur
    Sold,         // vendu à un brocanteur
    GivenToNpc,   // remis à un PNJ pour remplir une mission
    Unavailable   // caché / refus vendeur paliers 4-5
}