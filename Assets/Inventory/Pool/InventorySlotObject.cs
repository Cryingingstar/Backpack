using System;
using GameFramework.ObjectPool;
using UnityEngine;

public sealed class InventorySlotObject : ObjectBase
{
    public InventorySlotView View { get; private set; }

    public static InventorySlotObject Create(GameObject instance)
    {
        if (instance == null)
        {
            throw new ArgumentNullException(nameof(instance));
        }

        InventorySlotView view = instance.GetComponent<InventorySlotView>();
        if (view == null)
        {
            throw new InvalidOperationException("view == null");
        }

        InventorySlotObject slotObject = new InventorySlotObject();
        slotObject.Initialize(instance.name, instance);
        slotObject.View = view;
        return slotObject;
    }

    public void PrepareForStorage()
    {
        View.Unbind();
        View.gameObject.SetActive(false);
    }

    public void PrepareFirstSpawn()
    {
        View.gameObject.SetActive(true);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        View.gameObject.SetActive(true);
    }

    protected override void OnUnspawn()
    {
        View.Unbind();
        View.gameObject.SetActive(false);
        base.OnUnspawn();
    }

    protected override void Release(bool isShutdown)
    {
        if (Target is GameObject instance)
        {
            UnityEngine.Object.Destroy(instance);
        }

        View = null;
    }
}
