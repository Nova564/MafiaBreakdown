using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardDeckManager : MonoBehaviour
{
    [Header("Card Settings")]
    [SerializeField] private List<CardData> fullDeck = new List<CardData>();
    [SerializeField] private int handSize = 3;

    [Header("UI References")]
    [SerializeField] private Transform handContainer;

    [Header("Card Visual Settings")]
    [SerializeField] private Vector2 cardSize = new Vector2(100f, 140f);

    private List<CardData> drawPile = new List<CardData>();
    private List<GameObject> cardsInHand = new List<GameObject>();

    private void Start()
    {
        InitializeDeck();
        DrawInitialHand();
    }

    private void InitializeDeck()
    {
        drawPile.Clear();
        drawPile.AddRange(fullDeck);
        ShuffleDeck();
    }

    private void ShuffleDeck()
    {
        for (int i = drawPile.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            CardData temp = drawPile[i];
            drawPile[i] = drawPile[randomIndex];
            drawPile[randomIndex] = temp;
        }
    }

    private void DrawInitialHand()
    {
        for (int i = 0; i < handSize; i++)
        {
            DrawCard(i);
        }
    }

    private void DrawCard(int slotIndex)
    {
        if (drawPile.Count == 0)
        {
            InitializeDeck();
            Debug.Log("Deck reshuffled!");
        }

        if (drawPile.Count > 0)
        {
            CardData drawnCard = drawPile[0];
            drawPile.RemoveAt(0);

            CreateCardInHand(drawnCard, slotIndex);
        }
    }

    private void CreateCardInHand(CardData cardData, int slotIndex)
    {
        GameObject cardObj = new GameObject($"Card_{cardData.cardName}");
        cardObj.transform.SetParent(handContainer);

        RectTransform cardRect = cardObj.AddComponent<RectTransform>();
        cardRect.sizeDelta = cardSize;

        Image cardImage = cardObj.AddComponent<Image>();
        cardImage.color = cardData.cardColor;

        cardObj.AddComponent<CanvasGroup>();

        LayoutElement layoutElement = cardObj.AddComponent<LayoutElement>();
        layoutElement.preferredWidth = cardSize.x;
        layoutElement.preferredHeight = cardSize.y;

        DefenseCard defenseCard = cardObj.AddComponent<DefenseCard>();
        defenseCard.Initialize(cardData, this, slotIndex);

        if (slotIndex >= cardsInHand.Count)
        {
            cardsInHand.Add(cardObj);
        }
        else
        {
            if (cardsInHand[slotIndex] != null)
                Destroy(cardsInHand[slotIndex]);
            cardsInHand[slotIndex] = cardObj;
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(handContainer as RectTransform);
    }

    public void OnCardUsed(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < cardsInHand.Count)
        {
            cardsInHand[slotIndex] = null;

            StartCoroutine(DrawCardDelayed(slotIndex, 0.3f));
        }
    }

    private IEnumerator DrawCardDelayed(int slotIndex, float delay)
    {
        yield return new WaitForSeconds(delay);
        DrawCard(slotIndex);
    }

    public int GetDeckCount()
    {
        return drawPile.Count;
    }
}