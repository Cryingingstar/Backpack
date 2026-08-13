using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class InventoryDetailPopup : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text itemName;
    [SerializeField] private TMP_Text category;
    [SerializeField] private TMP_Text quantity;
    [SerializeField] private TMP_Text description;

    private void Awake()
    {
        if (root == null)
        {
            root = gameObject;
        }

        Hide();
    }

    public void Show(InventoryDetailViewModel viewModel)
    {
        EnsureRoot();

        if (viewModel == null || !viewModel.Visible)
        {
            Hide();
            return;
        }

        icon.sprite = viewModel.Icon;
        itemName.text = viewModel.Name;
        category.text = viewModel.Category;
        quantity.text = viewModel.Quantity.ToString();
        description.text = viewModel.Description;
        root.SetActive(true);
    }

    public void Hide()
    {
        EnsureRoot();

        if (root != null)
        {
            root.SetActive(false);
        }
    }

    private void EnsureRoot()
    {
        if (root == null)
        {
            root = gameObject;
        }
    }
}
