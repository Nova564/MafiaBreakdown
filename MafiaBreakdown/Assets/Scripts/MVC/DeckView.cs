using UnityEngine;
using UnityEngine.UI;

public class DeckView : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Transform handContainer;

    [Header("Card Settings")]
    [SerializeField] private Vector2 cardSize = new Vector2(100f, 140f);

    private DefenseCardController[] cardControllers;

    public void Initialize(int handSize)
    {
        cardControllers = new DefenseCardController[handSize];
    }

    public void DisplayCard(int slotIndex, CardData cardData, CardDeckController controller)
    {
        if (slotIndex < 0 || slotIndex >= cardControllers.Length)
        {
            return;
        }

        if (cardControllers[slotIndex] != null)
        {
            if (cardControllers[slotIndex].transform.parent == handContainer)
            {
                Destroy(cardControllers[slotIndex].gameObject);
            }
            cardControllers[slotIndex] = null;
        }

        GameObject cardObj = new GameObject($"Card_{cardData.cardName}");//nom cartes
        cardObj.transform.SetParent(handContainer);

        RectTransform cardRect = cardObj.AddComponent<RectTransform>();
        cardRect.sizeDelta = cardSize;

        Image cardImage = cardObj.AddComponent<Image>();
        cardImage.color = cardData.cardColor;

        CanvasGroup canvasGroup = cardObj.AddComponent<CanvasGroup>();

        LayoutElement layoutElement = cardObj.AddComponent<LayoutElement>();
        layoutElement.preferredWidth = cardSize.x;
        layoutElement.preferredHeight = cardSize.y;

        DefenseCardView cardView = cardObj.AddComponent<DefenseCardView>();
        DefenseCardController cardController = cardObj.AddComponent<DefenseCardController>();

        cardController.Initialize(cardData, slotIndex, controller);

        cardControllers[slotIndex] = cardController;

        LayoutRebuilder.ForceRebuildLayoutImmediate(handContainer as RectTransform);
    }

    public void RemoveCard(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < cardControllers.Length)
        {
            cardControllers[slotIndex] = null;
        }
    }

    public DefenseCardController GetCardController(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < cardControllers.Length)
            return cardControllers[slotIndex];
        return null;
    }
}