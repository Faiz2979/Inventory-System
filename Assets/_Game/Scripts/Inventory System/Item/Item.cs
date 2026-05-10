using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory System/Create Item")]
    public class Item : ScriptableObject
{
    public string itemName;
    public Sprite itemIcon;
    public bool isStackable;
    public int maxStackSize = 1;
    public ItemType itemType;
    public EquipmentType equipmentType;
}

public enum ItemType
{
    Weapon,
    Equipment,
    Consumable,
    Material,
    QuestItem,
    Miscellaneous
}

public enum EquipmentType
{
    None,
    Helmet,
    Chestplate,
    Leggings,
    Boots,
    Weapon,
    Shield,
    Accessory
}
