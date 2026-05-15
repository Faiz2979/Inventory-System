using System;
using System.Collections.Generic;

[Serializable]
public class ChestItemData
{
    public string itemID;
    public int slotIndex;
    public int amount;
}

[Serializable]
public class ChestSaveData
{
    public List<ChestItemData> items = new();
}