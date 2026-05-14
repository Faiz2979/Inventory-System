using UnityEngine;
using UnityEngine.EventSystems;

public class ResultSlot : BaseSlot
{
    [SerializeField] private CraftingSystem craftingSystem;
    private Item draggedItem;
    private int draggedAmount;
    protected override bool CanPlaceItem(Item item)
    {
        return false;
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        if (slotData.IsEmpty())
            return;

        draggedItem = slotData.item;
        draggedAmount = slotData.amount;

        draggedSlot = this;

        ShowDragIcon();

        icon.enabled = false;
        amountText.text = "";

        craftingSystem.Craft();
    }
    public override void OnEndDrag(PointerEventData eventData)
    {
        HideDragIcon();

        if (eventData.pointerEnter == null)
        {
            RefreshUI();
            draggedSlot = null;
            return;
        }

        BaseSlot targetSlot =
            eventData.pointerEnter.GetComponentInParent<BaseSlot>();

        if (targetSlot == null)
        {
            RefreshUI();
            draggedSlot = null;
            return;
        }

        if (!targetSlot.slotData.IsEmpty())
        {
            RefreshUI();
            draggedSlot = null;
            return;
        }

        targetSlot.slotData.item = draggedItem;
        targetSlot.slotData.amount = draggedAmount;

        targetSlot.RefreshUI();

        draggedItem = null;
        draggedAmount = 0;
    }

    public override void OnDrop(PointerEventData eventData)
    {
        draggedSlot.RefreshUI();
    }

    protected override void HandleDrop(BaseSlot from)
    {
        // Kosong
    }
}