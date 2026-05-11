using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{

    public Item item;
    private Image image;

    [HideInInspector] public Transform parentAfterDrag;


    void Start()
    {
        image = GetComponent<Image>();
        if (item != null)
        {
            image.sprite = item.itemIcon;
        }
    }

    public void InitializeItem(Item newItem)
    {
        image = GetComponent<Image>();
        item = newItem;
        image.sprite = newItem.itemIcon;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // handle the beginning of the drag operation
        image.raycastTarget = false; // Disable raycast target to allow dragging
        parentAfterDrag = transform.parent; // Store the original parent
        transform.SetParent(transform.root); // Move the item to the root of the hierarchy to ensure it is on top of other UI elements
    }

    public void OnDrag(PointerEventData eventData)
    {
        // handle the dragging of the item
        transform.position = eventData.position; // Move the item with the mouse cursor
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        image.raycastTarget = true; // Re-enable raycast target
        transform.SetParent(parentAfterDrag);
        transform.localPosition = Vector3.zero;
    }
}
