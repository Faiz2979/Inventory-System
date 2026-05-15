using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory System/Create Item")]
public class Item : ScriptableObject
{
    public string itemID;
    public string itemName;
    public Sprite itemIcon;
    public bool isStackable;
    public int maxStackSize = 1;
    public string description = "No description available.";
    public string tooltip = "No tooltip available.";
    public ItemType itemType;
    public EquipmentType equipmentType;
}

public enum ItemType
{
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
    Tools,
    Accessory
}
