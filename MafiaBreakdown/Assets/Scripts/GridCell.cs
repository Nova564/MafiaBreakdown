using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GridCell : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image cellImage;
    [SerializeField] private Color emptyColor = new Color(1f, 1f, 1f, 0.3f); // couleur quand y'a rien
    [SerializeField] private Color occupiedColor = new Color(0.5f, 1f, 0.5f, 0.5f); // couleur quand y'a une carte
    [SerializeField] private Color hoverColor = new Color(1f, 1f, 0.5f, 0.5f); // couleur en hover d'une cell

    private GameObject placedCard;
    private bool isOccupied = false;

    public bool IsOccupied => isOccupied;
    public int Row { get; set; }
    public int Column { get; set; }

    private void Awake()
    {
        if (cellImage == null)
            cellImage = GetComponent<Image>();

        SetCellEmpty();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null && !isOccupied)
        {
            DefenseCard draggedCard = eventData.pointerDrag.GetComponent<DefenseCard>();
            if (draggedCard != null && !draggedCard.IsPlaced)
            {
                SetCellHover();
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isOccupied)
        {
            SetCellEmpty();
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (isOccupied) return;

        DraggableCard card = eventData.pointerDrag?.GetComponent<DraggableCard>();
        if (card != null)
        {
            PlaceCard(card.gameObject);
        }
    }

    public void PlaceCard(GameObject card)
    {
        if (isOccupied) return;

        placedCard = card;
        isOccupied = true;

        RectTransform cardRect = card.GetComponent<RectTransform>();
        cardRect.SetParent(transform);
        cardRect.anchoredPosition = Vector2.zero;
        cardRect.sizeDelta = GetComponent<RectTransform>().sizeDelta;

        CanvasGroup cardCanvasGroup = card.GetComponent<CanvasGroup>();
        if (cardCanvasGroup != null)
        {
            cardCanvasGroup.blocksRaycasts = false;
        }

        SetCellOccupied();
    }

    public void RemoveCard()
    {
        if (placedCard != null)
        {
            Destroy(placedCard);
            placedCard = null;
        }
        isOccupied = false;
        SetCellEmpty();
    }

    public void SetCellEmpty()
    {
        if (cellImage != null)
            cellImage.color = emptyColor;
    }

    public void SetCellOccupied()
    {
        if (cellImage != null)
            cellImage.color = occupiedColor;
    }

    public void SetCellHover()
    {
        if (!isOccupied && cellImage != null)
            cellImage.color = hoverColor;
    }
}