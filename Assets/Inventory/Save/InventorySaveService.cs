using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public sealed class InventorySaveService
{
    private const string SaveFileName = "inventory.json";

    private readonly string savePath;

    public InventorySaveService()
    {
        savePath = Path.Combine(
            Application.persistentDataPath,
            SaveFileName);
    }

    public InventorySaveData Load()
    {
        if (!File.Exists(savePath))
        {
            return CreateDefaultData();
        }

        try
        {
            string json = File.ReadAllText(savePath);
            InventorySaveData data =
                JsonUtility.FromJson<InventorySaveData>(json);

            if (data == null)
            {
                throw new InvalidDataException("data == null");
            }

            if (data.Items == null)
            {
                data.Items = new List<InventorySaveItem>();
            }

            return data;
        }
        catch 
        {
            return CreateDefaultData();
        }
    }

    public void Save(List<InventoryRuntimeItem> items)
    {
        if (items == null)
        {
            throw new ArgumentNullException(nameof(items));
        }

        InventorySaveData data = new InventorySaveData();
        foreach (InventoryRuntimeItem item in items)
        {
            if (item.Quantity <= 0)
            {
                continue;
            }

            data.Items.Add(new InventorySaveItem
            {
                ItemId = item.ItemId,
                Quantity = item.Quantity
            });
        }

        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(savePath, json);
        }
        catch
        {
            
        }
    }

    private static InventorySaveData CreateDefaultData()
    {
        InventorySaveData data = new InventorySaveData();
        int[] quantities =
        {
            1, 20, 5, 1, 8, 12, 3, 24, 6, 15,
            2, 30, 9, 18, 4, 40, 7, 16, 11, 25,
            5, 32, 10, 14, 21, 6, 27, 13, 36, 1
        };

        for (int itemId = 0; itemId < quantities.Length; itemId++)
        {
            data.Items.Add(new InventorySaveItem
            {
                ItemId = itemId,
                Quantity = quantities[itemId]
            });
        }

        return data;
    }
}
