using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class InventoryPanel : MonoBehaviour
{
    [SerializeField] private Button allButton;
    [SerializeField] private Button equipmentButton;
    [SerializeField] private Button materialButton;
    [SerializeField] private Button fragmentButton;
    [SerializeField] private Button otherButton;
    [SerializeField] private Button overlayButton;

    [Header("Debug")]
    [SerializeField] private Button addRandomButton;
    [SerializeField] private Button removeRandomButton;

    [SerializeField] private TMP_Text spaceText;
    [SerializeField] private InventoryVirtualGrid grid;
    [SerializeField] private InventoryDetailPopup detailPopup;

    [SerializeField] private Color selectedTabColor = Color.white;
    [SerializeField] private Color normalTabColor =
        new Color(0.75f, 0.75f, 0.75f, 1f);

    private InventoryViewModel viewModel;
    private bool buttonListenersRegistered;

    public void InitializeGrid(InventorySlotPool slotPool)
    {
        if (grid == null)
        {
            throw new InvalidOperationException("grid == null");
        }

        grid.Initialize(slotPool, HandleItemClicked);
    }

    public void Bind(InventoryViewModel newViewModel)
    {
        if (newViewModel == null)
        {
            throw new ArgumentNullException(nameof(newViewModel));
        }

        UnsubscribeViewModel();
        viewModel = newViewModel;
        viewModel.StateChanged += RefreshState;
        viewModel.DetailChanged += RefreshDetail;

        RegisterButtonListeners();
        RefreshState();
        RefreshDetail();
    }

    private void RefreshState()
    {
        if (viewModel == null)
        {
            return;
        }

        spaceText.text = viewModel.SpaceText;
        grid.SetItems(viewModel.CurrentItems);
        UpdateTabColors();
    }

    private void RefreshDetail()
    {
        if (viewModel == null || !viewModel.Detail.Visible)
        {
            overlayButton.gameObject.SetActive(false);
            detailPopup.Hide();
            return;
        }

        overlayButton.gameObject.SetActive(true);
        detailPopup.Show(viewModel.Detail);
    }

    private void RegisterButtonListeners()
    {
        if (buttonListenersRegistered)
        {
            return;
        }

        allButton.onClick.AddListener(SelectAll);
        equipmentButton.onClick.AddListener(SelectEquipment);
        materialButton.onClick.AddListener(SelectMaterial);
        fragmentButton.onClick.AddListener(SelectFragment);
        otherButton.onClick.AddListener(SelectOther);
        overlayButton.onClick.AddListener(CloseDetail);

        if (addRandomButton != null)
        {
            addRandomButton.onClick.AddListener(DebugAddItem);
        }

        if (removeRandomButton != null)
        {
            removeRandomButton.onClick.AddListener(DebugRemoveItem);
        }

        buttonListenersRegistered = true;
    }

    private void RemoveButtonListeners()
    {
        if (!buttonListenersRegistered)
        {
            return;
        }

        allButton.onClick.RemoveListener(SelectAll);
        equipmentButton.onClick.RemoveListener(SelectEquipment);
        materialButton.onClick.RemoveListener(SelectMaterial);
        fragmentButton.onClick.RemoveListener(SelectFragment);
        otherButton.onClick.RemoveListener(SelectOther);
        overlayButton.onClick.RemoveListener(CloseDetail);

        if (addRandomButton != null)
        {
            addRandomButton.onClick.RemoveListener(DebugAddItem);
        }

        if (removeRandomButton != null)
        {
            removeRandomButton.onClick.RemoveListener(DebugRemoveItem);
        }

        buttonListenersRegistered = false;
    }

    private void UpdateTabColors()
    {
        SetTabColor(allButton, InventoryCategory.All);
        SetTabColor(equipmentButton, InventoryCategory.Equipment);
        SetTabColor(materialButton, InventoryCategory.Material);
        SetTabColor(fragmentButton, InventoryCategory.Fragment);
        SetTabColor(otherButton, InventoryCategory.Other);
    }

    private void SetTabColor(
        Button button,
        InventoryCategory category)
    {
        if (button.targetGraphic != null)
        {
            button.targetGraphic.color =
                viewModel.SelectedCategory == category
                    ? selectedTabColor
                    : normalTabColor;
        }
    }

    private void SelectAll()
    {
        viewModel?.SelectCategory(InventoryCategory.All);
    }

    private void SelectEquipment()
    {
        viewModel?.SelectCategory(InventoryCategory.Equipment);
    }

    private void SelectMaterial()
    {
        viewModel?.SelectCategory(InventoryCategory.Material);
    }

    private void SelectFragment()
    {
        viewModel?.SelectCategory(InventoryCategory.Fragment);
    }

    private void SelectOther()
    {
        viewModel?.SelectCategory(InventoryCategory.Other);
    }

    private void HandleItemClicked(int itemId)
    {
        viewModel?.SelectItem(itemId);
    }

    private void CloseDetail()
    {
        viewModel?.CloseDetail();
    }

    private void DebugAddItem()
    {
        viewModel?.DebugAddItem();
    }

    private void DebugRemoveItem()
    {
        viewModel?.DebugRemoveItem();
    }

    private void OnDestroy()
    {
        UnsubscribeViewModel();
        RemoveButtonListeners();
    }

    private void UnsubscribeViewModel()
    {
        if (viewModel == null)
        {
            return;
        }

        viewModel.StateChanged -= RefreshState;
        viewModel.DetailChanged -= RefreshDetail;
        viewModel = null;
    }
}
