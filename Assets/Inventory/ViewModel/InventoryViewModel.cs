using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class InventoryViewModel
{
    public event Action StateChanged;
    public event Action DetailChanged;

    private readonly InventoryEcsService ecsService;
    private readonly InventoryDatabase database;
    private readonly List<InventoryRuntimeItem> runtimeItems =
        new List<InventoryRuntimeItem>();
    private readonly List<InventoryItemViewModel> currentItems =
        new List<InventoryItemViewModel>();

    private int lastRevision = -1;

    public InventoryCategory SelectedCategory { get; private set; }

    public IReadOnlyList<InventoryItemViewModel> CurrentItems =>
        currentItems;

    public InventoryDetailViewModel Detail { get; private set; } =
        new InventoryDetailViewModel();

    public string SpaceText { get; private set; } = string.Empty;

    public InventoryViewModel(
        InventoryEcsService ecsService,
        InventoryDatabase database)
    {
        this.ecsService = ecsService ??
            throw new ArgumentNullException(nameof(ecsService));
        this.database = database != null
            ? database
            : throw new ArgumentNullException(nameof(database));
    }

    public void Initialize()
    {
        SelectedCategory = InventoryCategory.All;
        Refresh();
    }

    public void Tick()
    {
        if (ecsService.GetRevision() == lastRevision)
        {
            return;
        }

        Refresh();
    }

    public void SelectCategory(InventoryCategory category)
    {
        SelectedCategory = category;
        Refresh();
    }

    public void SelectItem(int itemId)
    {
        InventoryItemViewModel selectedItem = null;

        for (int i = 0; i < currentItems.Count; i++)
        {
            if (currentItems[i].ItemId == itemId)
            {
                selectedItem = currentItems[i];
                break;
            }
        }

        if (selectedItem == null)
        {
            return;
        }

        Detail = new InventoryDetailViewModel
        {
            Visible = true,
            ItemId = selectedItem.ItemId,
            Name = selectedItem.Name,
            Quantity = selectedItem.Quantity,
            Category = selectedItem.Category.ToString(),
            Icon = selectedItem.Icon,
            Description = selectedItem.Description
        };

        Debug.Log($"ItemId:{selectedItem.ItemId}, Name:{selectedItem.Name}, Quantity:{selectedItem.Quantity}");
        DetailChanged?.Invoke();
    }

    public void CloseDetail()
    {
        if (!Detail.Visible)
        {
            return;
        }

        Detail.Visible = false;
        DetailChanged?.Invoke();
    }

    public const int DebugItemId = 29;

    public void DebugAddItem()
    {
        if (!database.TryGet(DebugItemId, out ItemDefinition definition))
        {
            Debug.LogWarning(
                $"Cannot add debug item because ItemId {DebugItemId} is not configured.");
            return;
        }

        ecsService.AddItem(DebugItemId, 1);
        Debug.Log(
            $"Debug Add: ItemId={DebugItemId}, Name={definition.Name}, Amount=1");
    }

    public void DebugRemoveItem()
    {
        ecsService.GetItems(runtimeItems);
        bool found = false;
        for (int i = 0; i < runtimeItems.Count; i++)
        {
            if (runtimeItems[i].ItemId == DebugItemId)
            {
                found = true;
                break;
            }
        }

        if (!found)
        {
            Debug.LogWarning(
                $"Cannot remove debug item because ItemId {DebugItemId} is not held.");
            return;
        }

        ecsService.RemoveItem(DebugItemId, 1);
        string itemName = database.TryGet(DebugItemId, out ItemDefinition definition)
            ? definition.Name
            : "Unknown";
        Debug.Log(
            $"Debug Remove: ItemId={DebugItemId}, Name={itemName}, Amount=1");
    }

    private void Refresh()
    {
        ecsService.GetItems(runtimeItems);
        currentItems.Clear();

        foreach (InventoryRuntimeItem runtimeItem in runtimeItems)
        {
            if (!database.TryGet(
                    runtimeItem.ItemId,
                    out ItemDefinition definition))
            {
                continue;
            }

            if (SelectedCategory != InventoryCategory.All &&
                definition.Category != SelectedCategory)
            {
                continue;
            }

            currentItems.Add(new InventoryItemViewModel
            {
                ItemId = runtimeItem.ItemId,
                Name = definition.Name,
                Quantity = runtimeItem.Quantity,
                Category = definition.Category,
                Icon = definition.Icon,
                Description = definition.Description
            });
        }

        SpaceText =
            $"{ecsService.GetOccupiedCount()}/{InventoryEcsService.DefaultCapacity}";
        lastRevision = ecsService.GetRevision();
        StateChanged?.Invoke();
    }
}
