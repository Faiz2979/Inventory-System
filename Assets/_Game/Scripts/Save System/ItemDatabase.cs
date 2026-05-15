using System.Collections.Generic;
using UnityEngine;

public class ItemDatabase : MonoBehaviour
{
    public static ItemDatabase Instance;

    [SerializeField] private List<Item> items;

    private Dictionary<string, Item> itemLookup;

    private void Awake()
    {
        Instance = this;

        itemLookup = new Dictionary<string, Item>();

        foreach (var item in items)
        {
            itemLookup[item.itemID] = item;
        }
    }

    public Item GetItemByID(string id)
    {
        if (itemLookup.TryGetValue(id, out Item item))
            return item;

        return null;
    }
}