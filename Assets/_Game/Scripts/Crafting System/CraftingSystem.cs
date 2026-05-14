using UnityEngine;

public class CraftingSystem : MonoBehaviour
{
    [Header("Crafting Grid")]
    [SerializeField] private CraftingSlot[] craftingSlots;

    [SerializeField] private ResultSlot resultSlot;

    [Header("Recipes")]
    [SerializeField] private CraftingRecipe[] recipes;

    private CraftingRecipe currentRecipe;

    public resultItem CheckRecipe()
    {
        currentRecipe = null;

        foreach (var recipe in recipes)
        {
            if (MatchesRecipe(recipe))
            {
                currentRecipe = recipe;

                ShowResult(currentRecipe);


                return new resultItem
                {
                    item = recipe.result,
                    amount = recipe.resultAmount
                };
            }
        }

        ClearResult();

        return currentRecipe != null
            ? new resultItem { item = currentRecipe.result, amount = currentRecipe.resultAmount }
            : null;
    }

    private bool MatchesRecipe(CraftingRecipe recipe)
    {
        for (int i = 0; i < 9; i++)
        {
            Item slotItem = craftingSlots[i].slotData.item;
            Item recipeItem = recipe.pattern[i];

            if (slotItem != recipeItem)
                return false;
        }

        return true;
    }

    private void ShowResult(CraftingRecipe recipe)
    {
        resultSlot.slotData.item = recipe.result;
        resultSlot.slotData.amount = recipe.resultAmount;

        resultSlot.RefreshUI();
    }

    private void ClearResult()
    {
        resultSlot.slotData.Clear();

        resultSlot.RefreshUI();
    }

    public resultItem Craft()
    {
        if (currentRecipe == null)
            return null;

        for (int i = 0; i < 9; i++)
        {
            if (currentRecipe.pattern[i] == null)
                continue;

            craftingSlots[i].slotData.amount--;

            if (craftingSlots[i].slotData.amount <= 0)
            {
                craftingSlots[i].slotData.Clear();
            }

            craftingSlots[i].RefreshUI();
        }

        return CheckRecipe();
    }
}

public class resultItem
{
    public Item item;
    public int amount;
}