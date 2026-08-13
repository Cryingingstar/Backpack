using System;
using GameFramework.ObjectPool;
using UnityEngine;
using UnityGameFramework.Runtime;

public sealed class InventorySlotPool
{
    public const int DefaultPrewarmCount = 56;

    private const string PoolName = "Inventory.Slot";

    private GameObject slotPrefab;
    private Transform parent;
    private IObjectPool<InventorySlotObject> objectPool;
    private int createdCount;

    public void Initialize(GameObject prefab, Transform poolParent)
    {
        slotPrefab = prefab != null
            ? prefab
            : throw new ArgumentNullException(nameof(prefab));
        parent = poolParent != null
            ? poolParent
            : throw new ArgumentNullException(nameof(poolParent));

        ObjectPoolComponent objectPoolComponent =
            GameEntry.GetComponent<ObjectPoolComponent>();
        if (objectPoolComponent == null)
        {
            throw new InvalidOperationException("objectPoolComponent == null");
        }

        objectPool = objectPoolComponent.HasObjectPool<InventorySlotObject>(PoolName)
            ? objectPoolComponent.GetObjectPool<InventorySlotObject>(PoolName)
            : objectPoolComponent.CreateSingleSpawnObjectPool<InventorySlotObject>(
                PoolName,
                DefaultPrewarmCount,
                float.MaxValue,
                0);

        objectPool.Capacity = Math.Max(
            objectPool.Capacity,
            DefaultPrewarmCount);
        objectPool.ExpireTime = float.MaxValue;
        createdCount = objectPool.Count;

        Prewarm(DefaultPrewarmCount);
    }

    public void Prewarm(int count)
    {
        EnsureInitialized();

        if (count <= 0)
        {
            return;
        }

        objectPool.Capacity = Math.Max(objectPool.Capacity, count);

        while (createdCount < count)
        {
            InventorySlotObject slotObject = CreateSlotObject();
            slotObject.PrepareForStorage();
            objectPool.Register(slotObject, false);
            createdCount++;
        }
    }

    public InventorySlotView Acquire()
    {
        EnsureInitialized();

        InventorySlotObject slotObject = objectPool.Spawn();
        if (slotObject != null)
        {
            return slotObject.View;
        }

        slotObject = CreateSlotObject();
        objectPool.Register(slotObject, true);
        slotObject.PrepareFirstSpawn();
        createdCount++;
        return slotObject.View;
    }

    public void Release(InventorySlotView view)
    {
        if (view == null)
        {
            return;
        }

        EnsureInitialized();
        view.Unbind();
        objectPool.Unspawn(view.gameObject);
    }

    private InventorySlotObject CreateSlotObject()
    {
        GameObject instance = UnityEngine.Object.Instantiate(slotPrefab, parent);
        instance.name = $"{slotPrefab.name} [Pooled]";
        return InventorySlotObject.Create(instance);
    }

    private void EnsureInitialized()
    {
        if (objectPool == null)
        {
            throw new InvalidOperationException("objectPool == null");
        }
    }
}
