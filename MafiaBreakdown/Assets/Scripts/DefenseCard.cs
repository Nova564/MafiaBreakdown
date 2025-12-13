using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DefenseCard : MonoBehaviour
{
    [SerializeField] private Image cardImage;

    private Canvas canvas;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private bool isPlaced = false;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        canvas = GetComponentInParent<Canvas>();
    }

    public void StartDragging()
    {
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;
    }

    public void EndDragging(PointerEventData eventData)
    {
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        GridCell targetCell = eventData.pointerEnter?.GetComponent<GridCell>();

        if (targetCell != null && !targetCell.IsOccupied)
        {
            targetCell.PlaceCard(gameObject);
            isPlaced = true;
            canvasGroup.blocksRaycasts = false;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool IsPlaced => isPlaced;
}