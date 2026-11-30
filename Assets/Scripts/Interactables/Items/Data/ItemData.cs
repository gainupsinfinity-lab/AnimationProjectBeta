using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Vholnus/Items/Base Item", fileName = "New Item Data")]

public class ItemData : ScriptableObject
{
    public string ItemID;
    public string ItemName;
    public string ItemDescription;
    public Sprite ItemIcon;
    public bool CanStack = true;
    public int MaxStackAmount = 99;
    public GameObject ItemPrefab;
}
