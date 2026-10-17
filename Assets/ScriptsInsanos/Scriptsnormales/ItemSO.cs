using UnityEngine;

public enum ItemType
{
    Weapon,
    Equipment,
}

[CreateAssetMenu(fileName = "NewItem", menuName = "ScriptableObjects/Item")]
public class ItemSO : ScriptableObject
{
    public string itemName;
    public ItemType type;
    public float damage;
    public float attackSpeed;
    public float extraLife;
}