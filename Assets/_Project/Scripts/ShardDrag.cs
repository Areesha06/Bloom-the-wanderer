
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ShardDrag : MonoBehaviour,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public RectTransform correctPosition;
    public float snapDistance = 40f;

    private RectTransform rect;
    private Canvas canvas;
    private Vector2 startPosition;
    private int originalLayer;
    public bool placed = false;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        startPosition = rect.anchoredPosition;
        originalLayer = transform.GetSiblingIndex();

        GetComponent<Image>().alphaHitTestMinimumThreshold = 0.1f;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (placed)
            return;

        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (placed)
            return;

        rect.anchoredPosition +=
            eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (placed)
            return;

        float distance = Vector2.Distance(
            rect.position,
            correctPosition.position
        ) / canvas.scaleFactor;

        if (distance <= snapDistance)
        {
            rect.position = correctPosition.position;
            placed = true;

            GetComponent<Image>().raycastTarget = false;
        }
        else
        {
            rect.anchoredPosition = startPosition;
        }

        transform.SetSiblingIndex(originalLayer);
    }
}
