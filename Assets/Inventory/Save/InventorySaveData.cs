using System;
using System.Collections.Generic;

[Serializable]
public class InventorySaveData
{
    public List<InventorySaveItem> Items = new List<InventorySaveItem>();
}

[Serializable]
public class InventorySaveItem
{
    public int ItemId;
    public int Quantity;
}
