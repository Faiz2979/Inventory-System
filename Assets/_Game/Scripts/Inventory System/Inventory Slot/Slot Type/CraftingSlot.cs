using UnityEngine;
using UnityEngine.EventSystems;

public class CraftingSlot : BaseSlot
{
    [SerializeField]
    private CraftingSystem craftingManager;

    public override void OnDrop(PointerEventData eventData)
    {
        base.OnDrop(eventData);

        craftingManager.CheckRecipe();
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        base.OnEndDrag(eventData);

        craftingManager.CheckRecipe();
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        base.OnPointerClick(eventData);

        craftingManager.CheckRecipe();
    }
}