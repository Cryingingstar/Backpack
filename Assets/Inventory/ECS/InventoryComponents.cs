using Unity.Entities;

public struct InventoryTag : IComponentData
{
}

public struct InventoryMeta : IComponentData
{
    public int Capacity;
    public int Revision;
}

public struct InventoryItemElement : IBufferElementData
{
    public int ItemId;
    public int Quantity;
}
