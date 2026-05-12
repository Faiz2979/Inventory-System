using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlot :
    MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler,
    IDropHandler
{
    [Header("UI")]
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI amountText;

    [Header("Data")]
    public InventorySlotData slotData;

    [Header("Restrictions")]
    [Tooltip("If not None, only items of this equipment type can be placed in this slot.")]
    [SerializeField]
    private EquipmentType allowedEquipmentType = EquipmentType.None;

    [Header("Drag UI")]
    [SerializeField] private Image dragIcon;
    [SerializeField] private TextMeshProUGUI dragAmountText;

    private static InventorySlot draggedSlot;

    private bool IsDragging => draggedSlot == this;

    private void Start()
    {
        RefreshUI();

        HideDragIcon();
    }

    #region UI

    public void RefreshUI()
    {
        bool hasItem = slotData != null && !slotData.IsEmpty();

        icon.enabled = hasItem;
        dragIcon.enabled = hasItem;
        dragAmountText.enabled = hasItem;
        if (!hasItem)
        {
            amountText.text = "";
            return;
        }

        icon.sprite = slotData.item.itemIcon;

        amountText.text =
            slotData.amount > 1
            ? slotData.amount.ToString()
            : "";
    }

    private void ShowDragIcon()
    {
        if (slotData.IsEmpty())
            return;

        dragIcon.gameObject.SetActive(true);
        dragAmountText.gameObject.SetActive(true);

        dragIcon.sprite = slotData.item.itemIcon;
        dragIcon.raycastTarget = false;
        dragAmountText.raycastTarget = false;
        dragAmountText.text =
            slotData.amount > 1
            ? slotData.amount.ToString()
            : "";
    }

    private void HideDragIcon()
    {
        dragIcon.gameObject.SetActive(false);
        dragAmountText.gameObject.SetActive(false);
    }

    #endregion

    #region Drag & Drop

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (slotData.IsEmpty())
            return;

        draggedSlot = this;

        ShowDragIcon();

        icon.enabled = false;
        amountText.text = "";
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!IsDragging)
            return;

        dragIcon.transform.position = eventData.position;
        dragAmountText.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!IsDragging)
            return;

        RefreshUI();

        HideDragIcon();

        draggedSlot = null;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (draggedSlot == null || draggedSlot == this)
            return;

        Item draggedItem = draggedSlot.slotData.item;

        if (!CanPlaceItem(draggedItem))
        {
            Debug.Log(
                $"Cannot place item here. Allowed equipment type: {allowedEquipmentType}"
            );

            return;
        }

        // Stack item
        if (CanStackWith(draggedSlot))
        {
            slotData.amount += draggedSlot.slotData.amount;

            draggedSlot.slotData.Clear();

            RefreshUI();
            draggedSlot.RefreshUI();
        }
        else
        {
            SwapSlotData(draggedSlot, this);
        }

        HideDragIcon();

        draggedSlot = null;
    }

    #endregion

    #region Helpers

    private bool CanPlaceItem(Item item)
    {
        if (allowedEquipmentType == EquipmentType.None)
            return true;

        if (item == null)
            return true;

        return item.equipmentType == allowedEquipmentType;
    }

    private bool CanStackWith(InventorySlot other)
    {
        if (slotData.IsEmpty())
            return false;

        if (other.slotData.IsEmpty())
            return false;

        return
            slotData.item == other.slotData.item &&
            slotData.item.isStackable;
    }

    private void SwapSlotData(
        InventorySlot from,
        InventorySlot to
    )
    {
        InventorySlotData temp = new InventorySlotData
        {
            item = from.slotData.item,
            amount = from.slotData.amount
        };

        from.slotData.item = to.slotData.item;
        from.slotData.amount = to.slotData.amount;

        to.slotData.item = temp.item;
        to.slotData.amount = temp.amount;

        from.RefreshUI();
        to.RefreshUI();
    }

    #endregion
}