using System.Collections.Generic;
using UnityEngine;

public enum InventoryCategory
{
    All,
    Equipment,
    Material,
    Fragment,
    Other
}

[System.Serializable]
public class ItemDefinition
{
    public int Id;
    public string Name;
    public InventoryCategory Category;
    public Sprite Icon;

    [TextArea]
    public string Description;
}

[CreateAssetMenu(
    fileName = "InventoryDatabase",
    menuName = "Inventory/Database")]
public class InventoryDatabase : ScriptableObject
{
    public List<ItemDefinition> Items = new List<ItemDefinition>();

    private Dictionary<int, ItemDefinition> lookup;

    public void Initialize()
    {
        lookup = new Dictionary<int, ItemDefinition>(Items.Count);

        foreach (ItemDefinition item in Items)
        {
            if (item == null|| lookup.ContainsKey(item.Id))
            {
                continue;
            }

            lookup.Add(item.Id, item);
        }
    }

    public bool TryGet(
        int itemId,
        out ItemDefinition definition)
    {
        if (lookup == null)
        {
            Initialize();
        }

        return lookup.TryGetValue(itemId, out definition);
    }
}