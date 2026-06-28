using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StickyListController : MonoBehaviour
{
    [Header("References")] 
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform viewport;
    [SerializeField] private RectTransform stickyTopRect;
    [SerializeField] private RectTransform stickyBottomRect;
    [SerializeField] private StickyView stickyView;
    [SerializeField] private List<StickyListItem> stickyListItems;

    private StickyListItem _stickyListItem;
    private StickyState _currentState;

    private void Awake()
    {
        scrollRect.onValueChanged.AddListener(OnScroll);
    }

    private void Start()
    {
        foreach (var item in stickyListItems)
        {
            item.Setup(this);
        }
    }

    public void SelectItem(StickyListItem item)
    {
        if (_stickyListItem == item)
            return;

        if (_stickyListItem != null)
        {
            _stickyListItem.SetVisible(true);
            _stickyListItem.SetColor(false);
        }

        _stickyListItem = item;

        _currentState = StickyState.None;

        UpdateSticky();
    }

    private void OnScroll(Vector2 value)
    {
        UpdateSticky();
    }

    private void UpdateSticky()
    {
        if (_stickyListItem == null)
            return;

        Bounds bounds = GetItemBounds();

        var itemTop = bounds.max.y;
        var itemBottom = bounds.min.y;

        var viewportTop = viewport.rect.yMax;
        var viewportBottom = viewport.rect.yMin;

        StickyState newState;

        if (itemTop >= viewportTop)
            newState = StickyState.Top;
        else if (itemBottom <= viewportBottom)
            newState = StickyState.Bottom;
        else
            newState = StickyState.None;

        if (newState == _currentState)
            return;

        _currentState = newState;

        ApplyState();
    }

    private Bounds GetItemBounds()
    {
        return RectTransformUtility.CalculateRelativeRectTransformBounds(
            viewport,
            _stickyListItem.RectTransform);
    }

    private void ApplyState()
    {
        switch (_currentState)
        {
            case StickyState.None:

                stickyView.gameObject.SetActive(false);
                SetSelectedVisible(true);

                break;

            case StickyState.Top:

                stickyView.transform.SetParent(stickyTopRect, false);
                stickyView.gameObject.SetActive(true);

                stickyView.SetData(_stickyListItem);

                SetSelectedVisible(false);

                break;

            case StickyState.Bottom:

                stickyView.transform.SetParent(stickyBottomRect, false);
                stickyView.gameObject.SetActive(true);

                stickyView.SetData(_stickyListItem);

                SetSelectedVisible(false);

                break;
        }
    }

    private void SetSelectedVisible(bool visible)
    {
        _stickyListItem.SetVisible(visible);
    }
}