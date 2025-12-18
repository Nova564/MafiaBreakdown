using UnityEngine;
using UnityEngine.UI;

public class WeatherDeckView : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Transform weatherHandContainer;

    [Header("Card Settings")]
    [SerializeField] private float cardWidthRatio = 0.7f;

    [Header("Default Prefab")]
    [SerializeField] private GameObject defaultWeatherCardPrefab;

    private WeatherCardController[] cardControllers;
    private GameObject[] placeholderSlots;

    public void Initialize(int handSize)
    {
        cardControllers = new WeatherCardController[handSize];
        placeholderSlots = new GameObject[handSize];

        RectTransform containerRect = weatherHandContainer as RectTransform;
        float containerHeight = containerRect.rect.height;
        float cardWidth = containerHeight * cardWidthRatio;

        for (int i = 0; i < handSize; i++)
        {
            GameObject placeholder = new GameObject($"WeatherSlot_{i}"); //nom
            placeholder.transform.SetParent(weatherHandContainer, false);

            RectTransform placeholderRect = placeholder.AddComponent<RectTransform>();
            placeholderRect.sizeDelta = new Vector2(cardWidth, containerHeight);
            placeholderRect.localScale = Vector3.one;

            LayoutElement layoutElement = placeholder.AddComponent<LayoutElement>();
            layoutElement.preferredWidth = cardWidth;
            layoutElement.preferredHeight = containerHeight;
            layoutElement.flexibleWidth = 0f;
            layoutElement.flexibleHeight = 0f;

            Image slotImage = placeholder.AddComponent<Image>();
            slotImage.color = new Color(0.2f, 0.2f, 0.2f, 0.5f);

            placeholderSlots[i] = placeholder;
        }

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(containerRect);
    }

    public void DisplayCard(int slotIndex, WeatherCardsData cardData, WeatherCardDeckManager manager)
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

        GameObject prefabToUse = cardData.cardPrefab != null ? cardData.cardPrefab : defaultWeatherCardPrefab;

        if (prefabToUse == null)
        {
            Debug.LogError("[WeatherDeckView] Aucun prefab disponible pour la Weather Card");
            return;
        }

        GameObject cardObj = Instantiate(prefabToUse, placeholderSlots[slotIndex].transform);
        cardObj.name = $"WeatherCard_{cardData.cardName}";

        RectTransform cardRect = cardObj.GetComponent<RectTransform>();
        if (cardRect != null)
        {
            cardRect.anchorMin = Vector2.zero;
            cardRect.anchorMax = Vector2.one;
            cardRect.sizeDelta = Vector2.zero;
            cardRect.anchoredPosition = Vector2.zero;
            cardRect.localScale = Vector3.one;
        }

        WeatherCardView cardView = cardObj.GetComponent<WeatherCardView>();
        WeatherCardController cardController = cardObj.GetComponent<WeatherCardController>();

        if (cardController == null)
        {
            Debug.LogError($"[WeatherDeckView] WeatherCardController manquant sur le prefab");
            Destroy(cardObj);
            return;
        }

        cardController.Initialize(cardData, slotIndex, manager);
        cardControllers[slotIndex] = cardController;

        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(weatherHandContainer as RectTransform);
    }

    public void RemoveCard(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < cardControllers.Length)
        {
            if (cardControllers[slotIndex] != null)
            {
                Destroy(cardControllers[slotIndex].gameObject);
                cardControllers[slotIndex] = null;
            }
        }
    }
}