using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class InventoryVirtualGrid : MonoBehaviour
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform viewport;
    [SerializeField] private RectTransform content;

    [SerializeField] private float cellWidth = 120f;
    [SerializeField] private float cellHeight = 140f;
    [SerializeField] private float horizontalSpacing = 8f;
    [SerializeField] private float verticalSpacing = 8f;

    private const int Columns = 8;
    private const int Rows = 125;
    private const int OverscanRows = 1;
    private const int LogicalSlotCount = Columns * Rows;

    private readonly Dictionary<int, InventorySlotView> activeViews =
        new Dictionary<int, InventorySlotView>();
    private readonly List<int> releaseBuffer = new List<int>();

    private InventorySlotPool slotPool;
    private IReadOnlyList<InventoryItemViewModel> items =
        Array.Empty<InventoryItemViewModel>();
    private Action<int> onItemClick;
    private bool isInitialized;

    public void Initialize(
        InventorySlotPool pool,
        Action<int> itemClickCallback = null)
    {
        slotPool = pool ?? throw new ArgumentNullException(nameof(pool));
        onItemClick = itemClickCallback;

        if (scrollRect == null || viewport == null || content == null)
        {
            throw new InvalidOperationException("scrollRect == null || viewport == null || content == null");
        }

        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.onValueChanged.AddListener(OnScroll);

        Canvas.ForceUpdateCanvases();
        UpdateContentHeight();
        isInitialized = true;
        RefreshVisibleSlots();
    }

    public void SetItems(IReadOnlyList<InventoryItemViewModel> newItems)
    {
        EnsureInitialized();
        items = newItems ?? Array.Empty<InventoryItemViewModel>();
        RefreshVisibleSlots();
    }

    private void OnScroll(Vector2 value)
    {
        if (isInitialized)
        {
            RefreshVisibleSlots();
        }
    }

    private void RefreshVisibleSlots()
    {
        if (!isInitialized)
        {
            return;
        }

        CalculateVisibleRange(out int startIndex, out int endIndex);

        releaseBuffer.Clear();
        foreach (KeyValuePair<int, InventorySlotView> activeView in activeViews)
        {
            if (activeView.Key < startIndex || activeView.Key > endIndex)
            {
                releaseBuffer.Add(activeView.Key);
            }
        }

        for (int i = 0; i < releaseBuffer.Count; i++)
        {
            int virtualIndex = releaseBuffer[i];
            slotPool.Release(activeViews[virtualIndex]);
            activeViews.Remove(virtualIndex);
        }

        for (int virtualIndex = startIndex;
             virtualIndex <= endIndex;
             virtualIndex++)
        {
            if (!activeViews.TryGetValue(virtualIndex, out InventorySlotView view))
            {
                view = slotPool.Acquire();
                view.Initialize(onItemClick ?? HandleItemClick);
                activeViews.Add(virtualIndex, view);
            }

            view.transform.SetParent(content, false);
            SetPosition(view, virtualIndex);

            if (virtualIndex < items.Count)
            {
                view.Bind(items[virtualIndex]);
            }
            else
            {
                view.BindEmpty();
            }
        }
    }

    private void CalculateVisibleRange(
        out int startIndex,
        out int endIndex)
    {
        float stride = Mathf.Max(1f, cellHeight + verticalSpacing);
        float scrollOffset = Mathf.Max(0f, content.anchoredPosition.y);
        int firstVisibleRow = Mathf.FloorToInt(scrollOffset / stride);
        float viewportBottom =
            scrollOffset + Mathf.Max(0f, viewport.rect.height - 0.01f);
        int lastVisibleRow = Mathf.FloorToInt(viewportBottom / stride);

        int firstRow = Mathf.Max(0, firstVisibleRow - OverscanRows);
        int lastRow = Mathf.Min(Rows - 1, lastVisibleRow + OverscanRows);
        startIndex = firstRow * Columns;
        endIndex = Mathf.Min(
            LogicalSlotCount - 1,
            ((lastRow + 1) * Columns) - 1);
    }

    private void SetPosition(
        InventorySlotView view,
        int virtualIndex)
    {
        int row = virtualIndex / Columns;
        int column = virtualIndex % Columns;
        float x = column * (cellWidth + horizontalSpacing);
        float y = -row * (cellHeight + verticalSpacing);

        RectTransform rectTransform = view.transform as RectTransform;
        rectTransform.anchorMin = new Vector2(0f, 1f);
        rectTransform.anchorMax = new Vector2(0f, 1f);
        rectTransform.pivot = new Vector2(0f, 1f);
        rectTransform.anchoredPosition = new Vector2(x, y);
        rectTransform.sizeDelta = new Vector2(cellWidth, cellHeight);
    }

    private void UpdateContentHeight()
    {
        float height =
            Rows * cellHeight +
            (Rows - 1) * verticalSpacing;
        float width =
            Columns * cellWidth +
            (Columns - 1) * horizontalSpacing;

        content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
    }

    private void HandleItemClick(int itemId)
    {
        onItemClick?.Invoke(itemId);
    }

    private void OnDestroy()
    {
        if (scrollRect != null)
        {
            scrollRect.onValueChanged.RemoveListener(OnScroll);
        }
    }

    private void EnsureInitialized()
    {
        if (!isInitialized)
        {
            throw new InvalidOperationException("!isInitialized");
        }
    }
}
