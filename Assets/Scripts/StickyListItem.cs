using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StickyListItem : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Text label;
    [SerializeField] private Image image;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Color selectedColor;
    [SerializeField] private Color defaultColor;

    public RectTransform RectTransform => (RectTransform)transform;
    public Text Text => label;
    public Image Image => image;

    private StickyListController _controller;

    public void Setup(StickyListController controller)
    {
        _controller = controller;
    }

    public void SetVisible(bool value)
    {
        canvasGroup.alpha = value ? 1 : 0;
    }

    public void SetColor(bool value)
    {
        image.color = value ? selectedColor : defaultColor;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_controller != null)
        {
            _controller.SelectItem(this);
            SetColor(true);
        }
    }
}