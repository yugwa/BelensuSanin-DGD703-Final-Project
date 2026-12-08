using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class CabinetKey : MonoBehaviour, IDragHandler, IEndDragHandler
{
    [SerializeField] private RectTransform keyhole;
    [SerializeField] private Breathing breathing;
    [SerializeField] private Vector2 tipOffset;
    [SerializeField] private float snapDistance = 130f;

    [HideInInspector] public RectTransform Rect;
    [HideInInspector] public bool IsUsed;

    private bool canDrag;
    private Vector2 startPosition;

    private void Awake()
    {
        Rect = GetComponent<RectTransform>();
        breathing.enabled = false;
    }

    public void Activate()
    {
        canDrag = true;
        breathing.enabled = true;
        startPosition = Rect.anchoredPosition;
    }

    // The key follows the mouse
    public void OnDrag(PointerEventData eventData)
    {
        if (canDrag)
        {
            transform.position = eventData.position;
        }
    }

    // The player drops the key
    public void OnEndDrag(PointerEventData eventData)
    {
        if (canDrag == false) return;

        Vector2 lockPosition = keyhole.anchoredPosition - tipOffset;
        float distance = Vector2.Distance(Rect.anchoredPosition, lockPosition);

        if (distance < snapDistance)
        {
            canDrag = false;
            breathing.enabled = false;
            Rect.anchoredPosition = lockPosition;
            IsUsed = true;
        }
        else
        {
            Rect.DOAnchorPos(startPosition, 0.4f);
        }
    }
}
