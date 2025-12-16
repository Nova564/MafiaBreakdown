using UnityEngine;
using UnityEngine.UI;

public class DeckView : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Transform handContainer;

    [Header("Card Settings")]
    [SerializeField] private float cardWidthRatio = 0.7f;

    private DefenseCardController[] cardControllers;
    private GameObject[] placeholderSlots;

    public void Initialize(int handSize)
    {
        cardControllers = new DefenseCardController[handSize];
        placeholderSlots = new GameObject[handSize];

        RectTransform containerRect = handContainer as RectTransform;
        float containerHeight = containerRect.rect.height;
        float cardWidth = containerHeight * cardWidthRatio;

        for (int i = 0; i < handSize; i++)
        {
            GameObject placeholder = new GameObject($"Slot_{i}");
            placeholder.transform.SetParent(handContainer, false);

            RectTransform placeholderRect = placeholder.AddComponent<RectTransform>();
            placeholderRect.sizeDelta = new Vector2(cardWidth, containerHeight);
            placeholderRect.localScale = Vector3.one; // Forcer la scale à 1

            LayoutElement layoutElement = placeholder.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = cardWidth;
            layoutElement.preferredHeight = containerHeight;
            layoutElement.flexibleWidth = 0f; // Empêcher l'expansion en largeur
            layoutElement.flexibleHeight = 0f; // Empêcher l'expansion en hauteur

            placeholderSlots[i] = placeholder;
        }

        // Forcer la reconstruction du layout
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(containerRect);
    }

    public void DisplayCard(int slotIndex, CardData cardData, CardDeckController controller)
    {
        if (slotIndex < 0 || slotIndex >= cardControllers.Length)
        {
            return;
        }

        if (cardControllers[slotIndex] != null)
        {
            if (cardControllers[slotIndex].transform.parent == placeholderSlots[slotIndex].transform)
            {
                Destroy(cardControllers[slotIndex].gameObject);
            }
            cardControllers[slotIndex] = null;
        }

        RectTransform containerRect = handContainer as RectTransform;
        float containerHeight = containerRect.rect.height;
        float cardWidth = containerHeight * cardWidthRatio;

        GameObject cardObj = new GameObject($"Card_{cardData.cardName}");
        cardObj.transform.SetParent(placeholderSlots[slotIndex].transform, false);

        RectTransform cardRect = cardObj.AddComponent<RectTransform>();
        cardRect.anchorMin = Vector2.zero;
        cardRect.anchorMax = Vector2.one;
        cardRect.sizeDelta = Vector2.zero;
        cardRect.anchoredPosition = Vector2.zero;
        cardRect.localScale = Vector3.one; // Forcer la scale à 1

        Image cardImage = cardObj.AddComponent<Image>();
        cardImage.color = cardData.cardColor;

        CanvasGroup canvasGroup = cardObj.AddComponent<CanvasGroup>();

        DefenseCardView cardView = cardObj.AddComponent<DefenseCardView>();
        DefenseCardController cardController = cardObj.AddComponent<DefenseCardController>();

        cardController.Initialize(cardData, slotIndex, controller);

        cardControllers[slotIndex] = cardController;

        Canvas.ForceUpdateCanvases();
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