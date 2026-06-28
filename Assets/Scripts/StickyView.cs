using UnityEngine;
using UnityEngine.UI;

public class StickyView : MonoBehaviour
{
    [SerializeField] private Text label;
    [SerializeField] private Image image;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform rect;

    private void Awake()
    {
        canvasGroup.alpha = 0;
    }

    public void SetData(StickyListItem item)
    {
        SetText(item);
        SetSize(item);
        
        image.sprite = item.Image.sprite;
        image.color = item.Image.color;

        canvasGroup.alpha = 1;
    }

    private void SetText(StickyListItem item)
    {
        label.text = item.Text.text;
        label.color = item.Text.color;
        label.fontSize = item.Text.fontSize;
        label.alignment = item.Text.alignment;
    }

    private void SetSize(StickyListItem item)
    {
        var source = item.RectTransform;

        rect.sizeDelta = source.sizeDelta;
    }
}