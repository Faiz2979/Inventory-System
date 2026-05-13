using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public abstract class BaseSlot :
    MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler,
    IDropHandler,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    [Header("UI")]
    [SerializeField] protected Image icon;
    [SerializeField] protected TextMeshProUGUI amountText;

    [Header("Data")]
    public InventorySlotData slotData;

    [Header("Drag UI")]
    [SerializeField] protected Image dragIcon;
    [SerializeField] protected TextMeshProUGUI dragAmountText;

    protected static BaseSlot draggedSlot;

    protected bool IsDragging => draggedSlot == this;

    protected virtual void Start()
    {
        RefreshUI();
        HideDragIcon();
    }

    #region UI

    public virtual void RefreshUI()
    {
        bool hasItem = slotData != null && !slotData.IsEmpty();

        icon.enabled = hasItem;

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

    protected virtual void ShowDragIcon()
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

    protected virtual void HideDragIcon()
    {
        dragIcon.gameObject.SetActive(false);
        dragAmountText.gameObject.SetActive(false);
    }

    #endregion

    #region Drag

    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        if (slotData.IsEmpty())
            return;

        draggedSlot = this;

        ShowDragIcon();

        icon.enabled = false;
        amountText.text = "";
    }

    public virtual void OnDrag(PointerEventData eventData)
    {
        if (!IsDragging)
            return;

        dragIcon.transform.position = eventData.position;
        dragAmountText.transform.position = eventData.position;
    }

    public virtual void OnEndDrag(PointerEventData eventData)
    {
        RefreshUI();

        HideDragIcon();

        draggedSlot = null;
    }

    #endregion

    #region Drop

    public virtual void OnDrop(PointerEventData eventData)
    {
        if (draggedSlot == null || draggedSlot == this)
            return;

        if (!CanPlaceItem(draggedSlot.slotData.item))
            return;

        HandleDrop(draggedSlot);

        draggedSlot.RefreshUI();
        RefreshUI();

        draggedSlot.HideDragIcon();

        draggedSlot = null;
    }

    protected virtual void HandleDrop(BaseSlot from)
    {
        if (CanStackWith(from))
        {
            slotData.amount += from.slotData.amount;

            from.slotData.Clear();
        }
        else
        {
            SwapSlotData(from, this);
        }
    }

    #endregion

    #region Pointer

    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        if (slotData.IsEmpty())
            return;

        if (draggedSlot != null)
            return;

        TooltipViewer.Instance.ShowTooltip(
            slotData.item.itemName,
            slotData.item.description,
            eventData
        );
    }

    public virtual void OnPointerExit(PointerEventData eventData)
    {
        TooltipViewer.Instance.HideTooltip();
    }

    public virtual void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Right)
            return;

        if (draggedSlot == null)
            return;

        if (!slotData.IsEmpty())
            return;

        if (draggedSlot.slotData.amount <= 1)
            return;

        int splitAmount = draggedSlot.slotData.amount / 2;

        slotData.item = draggedSlot.slotData.item;
        slotData.amount = splitAmount;

        draggedSlot.slotData.amount -= splitAmount;
        draggedSlot.RefreshUI();
        HideDragIcon();
        RefreshUI();

        draggedSlot = null;
    }

    #endregion

    #region Helpers

    protected virtual bool CanPlaceItem(Item item)
    {
        return true;
    }

    protected bool CanStackWith(BaseSlot other)
    {
        if (slotData.IsEmpty())
            return false;

        if (other.slotData.IsEmpty())
            return false;

        return
            slotData.item == other.slotData.item &&
            slotData.item.isStackable;
    }

    protected void SwapSlotData(
        BaseSlot from,
        BaseSlot to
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
    }

    #endregion
}