using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DefenseCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Image cardImage;

    private Canvas canvas;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private bool isPlaced = false;
    private bool isDragging = false;
    private CardDeckManager deckManager;
    private int slotIndex;
    private CardData cardData;
    private Transform originalParent;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
            canvas = FindFirstObjectByType<Canvas>();
    }

    public void Initialize(CardData data, CardDeckManager manager, int slot)
    {
        cardData = data;
        deckManager = manager;
        slotIndex = slot;

        originalParent = transform.parent;

        if (cardImage == null)
            cardImage = GetComponent<Image>();

        if (cardImage != null && cardData != null)
        {
            cardImage.color = cardData.cardColor;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isPlaced) return;

        if (canvas == null)
        {
            Debug.LogError("no canvas");
            return;
        }

        isDragging = true;

        if (cardImage != null && cardData != null)
        {
            cardImage.color = cardData.defenseColor;
            cardImage.raycastTarget = false;
        }

        transform.SetParent(canvas.transform, true);

        rectTransform.sizeDelta = new Vector2(80f, 80f);

        StartDragging();

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint
        );
        rectTransform.localPosition = localPoint;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging || canvas == null) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint
        );
        rectTransform.localPosition = localPoint;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging) return;

        isDragging = false;

        GridCell targetCell = eventData.pointerEnter?.GetComponent<GridCell>();

        if (targetCell != null && !targetCell.IsOccupied)
        {
            EndDraggingSuccess(targetCell);

            if (deckManager != null)
            {
                deckManager.OnCardUsed(slotIndex);
            }
        }
        else
        {
            EndDraggingFailed();
        }
    }

    private void EndDraggingSuccess(GridCell targetCell)
    {
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = false;

        targetCell.PlaceCard(gameObject);
        isPlaced = true;
    }

    private void EndDraggingFailed()
    {
        if (originalParent != null)
        {
            transform.SetParent(originalParent);
            rectTransform.anchoredPosition = Vector2.zero;

            if (cardImage != null && cardData != null)
            {
                cardImage.color = cardData.cardColor;
                cardImage.raycastTarget = true;
            }

            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartDragging()
    {
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;
    }

    public bool IsPlaced => isPlaced;
}