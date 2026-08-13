using System;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

public struct InventoryRuntimeItem
{
    public int ItemId;
    public int Quantity;
}

public sealed class InventoryEcsService
{
    public const int DefaultCapacity = 1000;

    private readonly EntityManager entityManager;
    private readonly InventoryDatabase database;

    private Entity inventoryEntity;

    public InventoryEcsService(
        EntityManager entityManager,
        InventoryDatabase database)
    {
        this.entityManager = entityManager;
        this.database = database != null ? database
            : throw new ArgumentNullException(nameof(database));
    }

    public void Initialize(List<InventorySaveItem> initialItems)
    {
        if (IsInitialized())
        {
            entityManager.DestroyEntity(inventoryEntity);
        }

        inventoryEntity = entityManager.CreateEntity(
            typeof(InventoryTag),
            typeof(InventoryMeta));

        entityManager.SetComponentData(
            inventoryEntity,
            new InventoryMeta
            {
                Capacity = DefaultCapacity,
                Revision = 1
            });

        DynamicBuffer<InventoryItemElement> buffer =
            entityManager.AddBuffer<InventoryItemElement>(inventoryEntity);

        if (initialItems == null)
        {
            return;
        }

        foreach (InventorySaveItem saveItem in initialItems)
        {
            if (saveItem == null ||
                saveItem.Quantity <= 0 ||
                !database.TryGet(saveItem.ItemId, out _))
            {
                continue;
            }

            int existingIndex = FindItemIndex(buffer, saveItem.ItemId);
            if (existingIndex >= 0)
            {
                InventoryItemElement existingItem = buffer[existingIndex];
                existingItem.Quantity += saveItem.Quantity;
                buffer[existingIndex] = existingItem;
                continue;
            }

            if (buffer.Length >= DefaultCapacity)
            {
                break;
            }

            buffer.Add(new InventoryItemElement
            {
                ItemId = saveItem.ItemId,
                Quantity = saveItem.Quantity
            });
        }
    }

    public void GetItems(List<InventoryRuntimeItem> result)
    {
        if (result == null)
        {
            throw new ArgumentNullException(nameof(result));
        }

        EnsureInitialized();
        result.Clear();

        DynamicBuffer<InventoryItemElement> buffer =
            entityManager.GetBuffer<InventoryItemElement>(inventoryEntity);

        for (int i = 0; i < buffer.Length; i++)
        {
            InventoryItemElement item = buffer[i];
            result.Add(new InventoryRuntimeItem
            {
                ItemId = item.ItemId,
                Quantity = item.Quantity
            });
        }
    }

    public void AddItem(int itemId, int amount)
    {
        if (amount <= 0 || !database.TryGet(itemId, out _))
        {
            return;
        }

        EnsureInitialized();
        DynamicBuffer<InventoryItemElement> buffer =
            entityManager.GetBuffer<InventoryItemElement>(inventoryEntity);

        int itemIndex = FindItemIndex(buffer, itemId);
        if (itemIndex >= 0)
        {
            InventoryItemElement item = buffer[itemIndex];
            item.Quantity += amount;
            buffer[itemIndex] = item;
            IncrementRevision();
            return;
        }

        InventoryMeta meta =
            entityManager.GetComponentData<InventoryMeta>(inventoryEntity);
        if (buffer.Length >= meta.Capacity)
        {
            return;
        }

        buffer.Add(new InventoryItemElement
        {
            ItemId = itemId,
            Quantity = amount
        });
        IncrementRevision();
    }

    public void RemoveItem(int itemId, int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        EnsureInitialized();
        DynamicBuffer<InventoryItemElement> buffer =
            entityManager.GetBuffer<InventoryItemElement>(inventoryEntity);
        int itemIndex = FindItemIndex(buffer, itemId);

        if (itemIndex < 0)
        {
            return;
        }

        InventoryItemElement item = buffer[itemIndex];
        if (item.Quantity > amount)
        {
            item.Quantity -= amount;
            buffer[itemIndex] = item;
        }
        else
        {
            buffer.RemoveAt(itemIndex);
        }

        IncrementRevision();
    }

    public int GetRevision()
    {
        EnsureInitialized();
        return entityManager
            .GetComponentData<InventoryMeta>(inventoryEntity)
            .Revision;
    }

    public int GetOccupiedCount()
    {
        EnsureInitialized();
        return entityManager
            .GetBuffer<InventoryItemElement>(inventoryEntity)
            .Length;
    }

    private static int FindItemIndex(
        DynamicBuffer<InventoryItemElement> buffer,
        int itemId)
    {
        for (int i = 0; i < buffer.Length; i++)
        {
            if (buffer[i].ItemId == itemId)
            {
                return i;
            }
        }

        return -1;
    }

    private void IncrementRevision()
    {
        InventoryMeta meta =
            entityManager.GetComponentData<InventoryMeta>(inventoryEntity);
        meta.Revision++;
        entityManager.SetComponentData(inventoryEntity, meta);
    }

    private bool IsInitialized()
    {
        return inventoryEntity != Entity.Null &&
               entityManager.Exists(inventoryEntity);
    }

    private void EnsureInitialized()
    {
        if (!IsInitialized())
        {
            throw new InvalidOperationException("!IsInitialized()");
        }
    }
}
