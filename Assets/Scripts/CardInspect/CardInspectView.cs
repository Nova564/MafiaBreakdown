using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardInspectView : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject inspectPanel;
    [SerializeField] private Image overlayBackground;
    [SerializeField] private Image cardSpriteDisplay;
    [SerializeField] private Image descriptionBackground;
    [SerializeField] private TextMeshProUGUI cardTitleText;
    [SerializeField] private TextMeshProUGUI cardDescriptionText;

    [Header("Colors")]
    [SerializeField] private Color overlayColor = new Color(0f, 0f, 0f, 0.7f);
    [SerializeField] private Color descriptionBgColor = new Color(0f, 0f, 0f, 0.9f);

    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        SetupUI();
        Hide();
    }

    private void SetupUI()
    {
        if (inspectPanel == null)
        {
            return;
        }

        if (overlayBackground != null)
            overlayBackground.color = overlayColor;

        if (descriptionBackground != null)
            descriptionBackground.color = descriptionBgColor;
    }

    public void Show()
    {
        if (inspectPanel != null)
        {
            inspectPanel.SetActive(true);
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }
    }

    public void Hide()
    {
        if (inspectPanel != null)
        {
            inspectPanel.SetActive(false);
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }

    public void UpdateCardDisplay(CardData cardData, string description)
    {
        if (cardData == null) return;

        if (cardSpriteDisplay != null && cardData.cardSprite != null)
        {
            cardSpriteDisplay.sprite = cardData.cardSprite;
            cardSpriteDisplay.color = cardData.cardColor;
        }

        if (cardTitleText != null)
        {
            cardTitleText.text = cardData.cardName;
        }

        if (cardDescriptionText != null)
        {
            cardDescriptionText.text = description;
        }
    }
}