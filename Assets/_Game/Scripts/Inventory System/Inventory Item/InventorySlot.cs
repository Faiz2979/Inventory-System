using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        InventoryItem droppedItem =
            eventData.pointerDrag.GetComponent<InventoryItem>();

        if (droppedItem != null)
        {
            droppedItem.parentAfterDrag = transform;

            droppedItem.transform.SetParent(transform);
        }

    }
}

[System.Serializable]
public class InventorySlotData
{
    public Item item;
    public int amount;
}