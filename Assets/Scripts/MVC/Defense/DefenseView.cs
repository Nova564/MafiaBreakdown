using UnityEngine;
using UnityEngine.UI;

public class DefenseView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image defenseImage;
    [SerializeField] private RectTransform rectTransform;

    [Header("Healthbar")]
    [SerializeField] private Image healthFill;
    [SerializeField] private RectTransform healthBarContainer;

    private void Awake()
    {
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        if (defenseImage == null)
            defenseImage = GetComponent<Image>();
    }

    public void Initialize(CardData cardData, Vector2 cellSize)
    {
        if (defenseImage != null && cardData != null)
        {
            defenseImage.sprite = cardData.cardSprite;
            defenseImage.color = Color.white;
            defenseImage.preserveAspect = true;
        }

        if (rectTransform != null)
        {
            rectTransform.anchorMin = rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.sizeDelta = cellSize;
            rectTransform.localScale = Vector3.one;
        }

        SetHealthPercent(1f);
    }

    public void SetHealthPercent(float percent)
    {
        if (healthFill == null)
            return;

        percent = Mathf.Clamp01(percent);
        healthFill.fillAmount = percent;

        if (percent > 0.5f)
            healthFill.color = Color.green;
        else if (percent > .25f)
            healthFill.color = Color.yellow;
        else
            healthFill.color = Color.red;

        if (healthBarContainer != null)
            healthBarContainer.gameObject.SetActive(percent < 0.999f); // Optionnel: pour désactiver la healthbar si la vie est à 100%
    }
}