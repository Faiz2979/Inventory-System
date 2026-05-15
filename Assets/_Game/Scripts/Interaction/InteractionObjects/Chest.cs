using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Chest : InteractionObject
{
    [Header("Chest")]
    public string chestID;

    [SerializeField] private GameObject chestUI;
    [SerializeField] private ChestSlot[] chestSlots;

    private string SavePath =>
        Path.Combine(
            Application.persistentDataPath,
            $"chest_{chestID}.json"
        );

    public override void Interact()
    {
        UIManager.Instance.OpenChest();

        LoadChestData();

        Debug.Log($"Opened chest {chestID}");
    }
    public override void StopInteract()
    {
        CloseChest();
    }

    public void CloseChest()
    {
        SaveChestData();

        chestUI.SetActive(false);
    }

    public void SaveChestData()
    {
        ChestSaveData saveData = new ChestSaveData();

        for (int i = 0; i < chestSlots.Length; i++)
        {
            var slot = chestSlots[i];

            if (slot.slotData.IsEmpty())
                continue;

            saveData.items.Add(new ChestItemData
            {
                slotIndex = i,
                itemID = slot.slotData.item.itemID,
                amount = slot.slotData.amount
            });
        }

        string json = JsonUtility.ToJson(saveData, true);

        File.WriteAllText(SavePath, json);

        Debug.Log($"Chest saved: {SavePath}");
    }
    public void LoadChestData()
    {
        if (!File.Exists(SavePath))
        {
            ClearSlots();
            return;
        }

        string json = File.ReadAllText(SavePath);

        ChestSaveData saveData =
            JsonUtility.FromJson<ChestSaveData>(json);

        ClearSlots();

        foreach (var itemData in saveData.items)
        {
            if (itemData.slotIndex < 0 ||
                itemData.slotIndex >= chestSlots.Length)
                continue;

            Item item =
                ItemDatabase.Instance.GetItemByID(itemData.itemID);

            if (item == null)
                continue;

            ChestSlot slot = chestSlots[itemData.slotIndex];

            slot.slotData.item = item;
            slot.slotData.amount = itemData.amount;

            slot.RefreshUI();
        }

        Debug.Log($"Chest loaded: {SavePath}");
    }
    
    private void ClearSlots()
    {
        foreach (var slot in chestSlots)
        {
            slot.slotData.Clear();
            slot.RefreshUI();
        }
    }
}