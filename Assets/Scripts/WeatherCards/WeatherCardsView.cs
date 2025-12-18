using UnityEngine;
using UnityEngine.UI;

public class WeatherCardView : MonoBehaviour
{
    [SerializeField] private Image cardImage;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Color originalColor;

    public RectTransform RectTransform => rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (cardImage == null)
            cardImage = GetComponent<Image>();
    }

    public void Initialize(WeatherCardsData cardData)
    {
        if (cardImage != null && cardData != null)
        {
            if (cardData.cardSprite != null)
            {
                cardImage.sprite = cardData.cardSprite;
            }

            cardImage.color = cardData.cardColor;
            originalColor = cardData.cardColor;
            cardImage.raycastTarget = true;
        }

        gameObject.SetActive(true);
    }

    public void SetHoverState(bool isHovering)
    {
        if (cardImage != null)
        {
            if (isHovering)
            {
                cardImage.color = Color.Lerp(originalColor, Color.white, 0.3f);
                rectTransform.localScale = Vector3.one * 1.05f;
            }
            else
            {
                cardImage.color = originalColor;
                rectTransform.localScale = Vector3.one;
            }
        }
    }
}