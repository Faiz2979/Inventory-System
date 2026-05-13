using UnityEngine;

public class EquipmentSlot : BaseSlot
{
    [SerializeField]
    private EquipmentType allowedEquipmentType;

    protected override bool CanPlaceItem(Item item)
    {
        if (item == null)
            return true;

        return item.equipmentType == allowedEquipmentType;
    }
}