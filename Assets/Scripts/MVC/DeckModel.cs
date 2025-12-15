using System;
using System.Collections.Generic;
using UnityEngine;

public class DeckModel
{
    private List<CardData> fullDeck;
    private List<CardData> drawPile;
    private CardData[] hand;
    private int handSize;

    public int HandSize => handSize;
    public int DeckCount => drawPile.Count;

    public event Action<int, CardData> OnCardDrawn;
    public event Action<int> OnCardUsed;

    public DeckModel(List<CardData> deckCards, int handSize)
    {
        this.fullDeck = new List<CardData>(deckCards);
        this.handSize = handSize;
        this.hand = new CardData[handSize];

        InitializeDeck();
    }

    private void InitializeDeck()
    {
        drawPile = new List<CardData>(fullDeck);
        ShuffleDeck();
    }

    private void ShuffleDeck()
    {
        for (int i = drawPile.Count - 1; i > 0; i--)
        {
            int randomIndex = UnityEngine.Random.Range(0, i + 1);
            CardData temp = drawPile[i];
            drawPile[i] = drawPile[randomIndex];
            drawPile[randomIndex] = temp;
        }
    }

    public void DrawInitialHand()
    {
        for (int i = 0; i < handSize; i++)
        {
            DrawCard(i);
        }
    }

    public CardData DrawCard(int slotIndex)
    {
        if (drawPile.Count == 0)
        {
            InitializeDeck();
        }

        if (drawPile.Count > 0 && slotIndex >= 0 && slotIndex < handSize)
        {
            CardData drawnCard = drawPile[0];
            drawPile.RemoveAt(0);
            hand[slotIndex] = drawnCard;

            OnCardDrawn?.Invoke(slotIndex, drawnCard);
            return drawnCard;
        }

        return null;
    }

    public void UseCard(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < handSize && hand[slotIndex] != null)
        {
            hand[slotIndex] = null;
            OnCardUsed?.Invoke(slotIndex);
        }
    }

    public CardData GetCardInHand(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < handSize)
            return hand[slotIndex];
        return null;
    }
}