using UnityEngine;
using UnityEngine.UI;

public class DeckView : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Transform handContainer;

    [Header("Card Settings")]
    [SerializeField] private float cardWidthRatio = 0.7f;

    [Header("Default Prefab")]
    [SerializeField] private GameObject defaultCardPrefab;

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
            placeholderRect.localScale = Vector3.one;

            LayoutElement layoutElement = placeholder.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = cardWidth;
            layoutElement.preferredHeight = containerHeight;
            layoutElement.flexibleWidth = 0f;
            layoutElement.flexibleHeight = 0f;

            placeholderSlots[i] = placeholder;
        }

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

        GameObject prefabToUse = cardData.cardPrefab != null ? cardData.cardPrefab : defaultCardPrefab;

        if (prefabToUse == null)
        {
            return;
        }

        GameObject cardObj = Instantiate(prefabToUse, placeholderSlots[slotIndex].transform);
        cardObj.name = $"Card_{cardData.cardName}";

        RectTransform cardRect = cardObj.GetComponent<RectTransform>();
        if (cardRect != null)
        {
            cardRect.anchorMin = Vector2.zero;
            cardRect.anchorMax = Vector2.one;
            cardRect.sizeDelta = Vector2.zero;
            cardRect.anchoredPosition = Vector2.zero;
            cardRect.localScale = Vector3.one;
        }

        DefenseCardView cardView = cardObj.GetComponent<DefenseCardView>();
        DefenseCardController cardController = cardObj.GetComponent<DefenseCardController>();

        if (cardController == null)
        {
            Debug.LogError($"[DeckView] DefenseCardController manquant sur le prefab");
            Destroy(cardObj);
            return;
        }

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
}