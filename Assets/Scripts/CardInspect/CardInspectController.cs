using UnityEngine;

public class CardInspectController : MonoBehaviour
{
    private static CardInspectController instance;
    public static CardInspectController Instance => instance;

    private CardInspectModel model;
    private CardInspectView view;

    [Header("Input Settings")]
    [SerializeField] private KeyCode inspectKey = KeyCode.F;
    [SerializeField] private KeyCode closeKey = KeyCode.Escape;

    private DefenseCardController hoveredCard;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        model = new CardInspectModel();
        view = GetComponent<CardInspectView>();

        if (view == null)
        {
            Debug.LogError("cardinspect view manquant sur :  " + gameObject.name);
            return;
        }

        model.OnCardInspected += OnCardInspected;
        model.OnInspectClosed += OnInspectClosed;
    }

    private void Update()
    {
        if (model == null) return;

        if (model.IsInspecting)
        {
            if (Input.GetKeyDown(closeKey) || Input.GetKeyDown(inspectKey))
            {
                CloseInspect();
            }
        }
        else
        {
            if (Input.GetKeyDown(inspectKey) && hoveredCard != null)
            {
                InspectCard(hoveredCard.Model.CardData);
            }
        }
    }

    public void SetHoveredCard(DefenseCardController card)
    {
        hoveredCard = card;
    }

    public void ClearHoveredCard(DefenseCardController card)
    {
        if (hoveredCard == card)
        {
            hoveredCard = null;
        }
    }

    private void InspectCard(CardData cardData)
    {
        if (cardData == null) return;
        model.InspectCard(cardData);
    }

    private void CloseInspect()
    {
        model.CloseInspect();
    }

    private void OnCardInspected(CardData cardData)
    {
        string description = model.GetCardDescription();
        view.UpdateCardDisplay(cardData, description);
        view.Show();
    }

    private void OnInspectClosed()
    {
        view.HideWithAnimation();
    }

    private void OnDestroy()
    {
        if (model != null)
        {
            model.OnCardInspected -= OnCardInspected;
            model.OnInspectClosed -= OnInspectClosed;
        }

        if (instance == this)
            instance = null;
    }
}