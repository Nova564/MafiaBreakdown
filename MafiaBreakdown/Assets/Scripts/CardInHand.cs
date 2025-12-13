using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardInHand : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private GameObject defenseCardPrefab; 
    [SerializeField] private Image cardImage;
    [SerializeField] private string cardName = "Defense Card"; //default nom

    private Canvas canvas;
    private GameObject draggedInstance;

    private void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
            canvas = FindFirstObjectByType<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        draggedInstance = Instantiate(defenseCardPrefab, canvas.transform);
        RectTransform draggedRect = draggedInstance.GetComponent<RectTransform>();
        draggedRect.position = transform.position;

        DefenseCard defenseCard = draggedInstance.GetComponent<DefenseCard>();
        if (defenseCard != null)
        {
            defenseCard.StartDragging();
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (draggedInstance != null)
        {
            RectTransform draggedRect = draggedInstance.GetComponent<RectTransform>();
            draggedRect.position = eventData.position;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (draggedInstance == null) return;

        DefenseCard defenseCard = draggedInstance.GetComponent<DefenseCard>();
        if (defenseCard != null)
        {
            defenseCard.EndDragging(eventData);
        }
    }
}