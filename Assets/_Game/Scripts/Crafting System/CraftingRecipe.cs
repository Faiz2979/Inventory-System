using UnityEngine;

[CreateAssetMenu(menuName = "Crafting/Shaped Recipe")]
public class CraftingRecipe : ScriptableObject
{
    [Header("3x3 Pattern")]
    public Item[] pattern = new Item[9];

    [Header("Result")]
    public Item result;

    public int resultAmount = 1;
}