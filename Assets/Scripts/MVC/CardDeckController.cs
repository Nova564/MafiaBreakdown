using System.Collections;
using UnityEngine;

public class CardDeckController : MonoBehaviour
{
    [Header("Deck Configuration")]
    [SerializeField] private CardData[] deckCards;
    [SerializeField] private int handSize = 3;

    [Header("References")]
    [SerializeField] private DeckView deckView;
    [SerializeField] private GridController gridController;
    [SerializeField] private ElixirController elixirController;

    private DeckModel deckModel;

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (deckCards == null || deckCards.Length == 0)
        {
            return;
        }

        if (deckView == null)
        {
            return;
        }


        deckModel = new DeckModel(new System.Collections.Generic.List<CardData>(deckCards), handSize);
        deckView.Initialize(handSize);

        deckModel.OnCardDrawn += OnCardDrawn;
        deckModel.OnCardUsed += OnCardUsed;

        if (gridController != null)
        {
            gridController.SetDeckController(this);
        }
        else
        {
            Debug.LogWarning("[CardDeckController] gridcontroller est null");
        }
        deckModel.DrawInitialHand();
    }

    private void OnCardDrawn(int slotIndex, CardData cardData)
    {
        deckView.DisplayCard(slotIndex, cardData, this);
    }

    private void OnCardUsed(int slotIndex)
    {
        deckView.RemoveCard(slotIndex);
        StartCoroutine(DrawCardDelayed(slotIndex, 0.3f));
    }

    public void OnCardPlaced(int slotIndex)
    {
        deckModel.UseCard(slotIndex);
    }

    public bool TryPlaceCard(int row, int column, DefenseCardController cardController)
    {
        if (gridController == null || cardController == null || cardController.Model?.CardData == null)
            return false;

        int cost = cardController.Model.CardData.elixirCost;

        if (elixirController != null && !elixirController.CanSpend(cost))
            return false;

        bool placed = gridController.TryPlaceDefense(row, column, cardController);
        if (!placed)
            return false;

        if (elixirController != null)
            elixirController.TrySpend(cost);

        return true;
    }

    private IEnumerator DrawCardDelayed(int slotIndex, float delay)
    {
        yield return new WaitForSeconds(delay);
        deckModel.DrawCard(slotIndex);
    }

    private void OnDestroy()
    {
        if (deckModel != null)
        {
            deckModel.OnCardDrawn -= OnCardDrawn;
            deckModel.OnCardUsed -= OnCardUsed;
        }
    }
}