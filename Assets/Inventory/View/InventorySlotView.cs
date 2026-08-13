using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class InventorySlotView : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text itemName;
    [SerializeField] private TMP_Text quantity;
    [SerializeField] private Button button;

    private int itemId = -1;
    private bool isBound;
    private bool isInitialized;
    private Action<int> onClick;

    public void Initialize(Action<int> clickCallback)
    {
        if (isInitialized)
        {
            return;
        }

        onClick = clickCallback ??
            throw new ArgumentNullException(nameof(clickCallback));
        button.onClick.AddListener(HandleClick);
        isInitialized = true;
    }

    public void Bind(InventoryItemViewModel viewModel)
    {
        if (viewModel == null)
        {
            throw new ArgumentNullException(nameof(viewModel));
        }

        itemId = viewModel.ItemId;
        icon.sprite = viewModel.Icon;
        itemName.text = viewModel.Name;
        quantity.text = viewModel.Quantity.ToString();
        button.interactable = true;
        isBound = true;
    }

    public void BindEmpty()
    {
        itemId = -1;
        icon.sprite = null;
        itemName.text = string.Empty;
        quantity.text = string.Empty;
        button.interactable = false;
        isBound = false;
    }

    public void Unbind()
    {
        itemId = -1;
        icon.sprite = null;
        itemName.text = string.Empty;
        quantity.text = string.Empty;
        button.interactable = false;
        isBound = false;
    }

    private void HandleClick()
    {
        if (isBound)
        {
            onClick?.Invoke(itemId);
        }
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(HandleClick);
        }
    }
}
