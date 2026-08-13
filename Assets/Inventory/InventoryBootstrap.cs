using System;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

public sealed class InventoryBootstrap : MonoBehaviour
{
    [SerializeField] private InventoryDatabase database;
    [SerializeField] private InventoryPanel panel;
    [SerializeField] private InventorySlotView slotPrefab;
    [SerializeField] private Transform poolRoot;

    private readonly List<InventoryRuntimeItem> saveItems =
        new List<InventoryRuntimeItem>();

    private InventorySaveService saveService;
    private InventoryEcsService ecsService;
    private InventorySlotPool slotPool;
    private InventoryViewModel viewModel;

    private void Start()
    {
        ValidateReferences();
        database.Initialize();

        saveService = new InventorySaveService();
        InventorySaveData saveData = saveService.Load();

        World world = World.DefaultGameObjectInjectionWorld;
        if (world == null || !world.IsCreated)
        {
            throw new InvalidOperationException("world == null || !world.IsCreated");
        }

        ecsService = new InventoryEcsService(
            world.EntityManager,
            database);
        ecsService.Initialize(saveData.Items);

        slotPool = new InventorySlotPool();
        slotPool.Initialize(slotPrefab.gameObject, poolRoot);
        panel.InitializeGrid(slotPool);

        viewModel = new InventoryViewModel(ecsService, database);
        viewModel.Initialize();
        panel.Bind(viewModel);
    }

    private void Update()
    {
        viewModel?.Tick();
    }

    private void OnApplicationQuit()
    {
        if (ecsService == null || saveService == null)
        {
            return;
        }

        ecsService.GetItems(saveItems);
        saveService.Save(saveItems);
    }

    private void ValidateReferences()
    {
        if (database == null)
        {
            throw new InvalidOperationException("database == null");
        }

        if (panel == null)
        {
            throw new InvalidOperationException("panel == null");
        }

        if (slotPrefab == null)
        {
            throw new InvalidOperationException("slotPrefab == null");
        }

        if (poolRoot == null)
        {
            throw new InvalidOperationException("poolRoot == null");
        }
    }
}
