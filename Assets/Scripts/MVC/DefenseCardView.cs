using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DefenseCardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image cardImage;
    [SerializeField] private Image healthBarFill;
    [SerializeField] private RectTransform healthBarContainer;
    [SerializeField] private TextMeshProUGUI elixirText;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Transform originalParent;
    private int originalSiblingIndex;
    private DefenseCardController controller;

    public RectTransform RectTransform => rectTransform;
    public CanvasGroup CanvasGroup => canvasGroup;
    public Transform OriginalParent => originalParent;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        rectTransform.localScale = Vector3.one;

        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (cardImage == null)
            cardImage = GetComponent<Image>();

        controller = GetComponent<DefenseCardController>();

        SetupHealthBar();
    }

    private void SetupHealthBar()
    {
        if (healthBarContainer == null)
        {
            GameObject healthBarObj = new GameObject("HealthBar");
            healthBarObj.transform.SetParent(transform, false);

            healthBarContainer = healthBarObj.AddComponent<RectTransform>();
            healthBarContainer.anchorMin = new Vector2(0, 1);
            healthBarContainer.anchorMax = new Vector2(1, 1);
            healthBarContainer.pivot = new Vector2(0.5f, 0);
            healthBarContainer.anchoredPosition = new Vector2(0, 5);
            healthBarContainer.sizeDelta = new Vector2(0, 5);
            healthBarContainer.localScale = Vector3.one;

            GameObject bgObj = new GameObject("Background");
            bgObj.transform.SetParent(healthBarContainer, false);
            Image bg = bgObj.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            RectTransform bgRect = bg.rectTransform;
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            bgRect.localScale = Vector3.one;

            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(healthBarContainer, false);
            healthBarFill = fillObj.AddComponent<Image>();
            healthBarFill.color = Color.cyan;
            healthBarFill.type = Image.Type.Filled;
            healthBarFill.fillMethod = Image.FillMethod.Horizontal;
            healthBarFill.fillOrigin = (int)Image.OriginHorizontal.Left;

            RectTransform fillRect = healthBarFill.rectTransform;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;
            fillRect.anchoredPosition = Vector2.zero;
            fillRect.localScale = Vector3.one;

            healthBarContainer.gameObject.SetActive(false);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (CardInspectController.Instance != null && controller != null)
        {
            CardInspectController.Instance.SetHoveredCard(controller);
        }

        if (controller != null)
        {
            controller.OnPointerEnter();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (CardInspectController.Instance != null && controller != null)
        {
            CardInspectController.Instance.ClearHoveredCard(controller);
        }

        if (controller != null)
        {
            controller.OnPointerExit();
        }
    }

    public void Initialize(CardData cardData)
    {
        originalParent = transform.parent;
        originalSiblingIndex = transform.GetSiblingIndex();

        if (cardImage != null && cardData != null)
        {
            if (cardData.cardSprite != null)
            {
                cardImage.sprite = cardData.cardSprite;
            }

            cardImage.color = cardData.cardColor;
            cardImage.raycastTarget = true;
        }
        if (elixirText != null)
        {
            elixirText.text = cardData.elixirCost.ToString();
        }
        gameObject.SetActive(true);
    }

    public void SetHealthPercent(float percent)
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = Mathf.Clamp01(percent);

            if (percent > 0.75f)
                healthBarFill.color = Color.cyan;
            else if (percent > 0.5f)
                healthBarFill.color = Color.green;
            else if (percent > 0.25f)
                healthBarFill.color = Color.yellow;
            else
                healthBarFill.color = Color.red;

            if (healthBarContainer != null)
            {
                healthBarContainer.gameObject.SetActive(percent < 1f);
            }
        }
    }

    public void SetColor(Color color)
    {
        if (cardImage != null)
        {
            cardImage.color = color;
        }
    }

    public void SetRaycastTarget(bool enabled)
    {
        if (cardImage != null)
        {
            cardImage.raycastTarget = enabled;
        }
    }

    public void SetAlpha(float alpha)
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = alpha;
        }
    }

    public void SetBlocksRaycasts(bool blocks)
    {
        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = blocks;
        }
    }

    public void SetPosition(Vector2 position)
    {
        rectTransform.localPosition = position;
    }

    public void SetSize(Vector2 size)
    {
        rectTransform.sizeDelta = size;
    }

    public void SetParent(Transform parent, bool worldPositionStays = true)
    {
        transform.SetParent(parent, worldPositionStays);
        rectTransform.localScale = Vector3.one;
    }

    public void PrepareForDrag(Transform dragParent, float widthMultiplier, float heightMultiplier)
    {
        Vector2 currentSize = Vector2.zero;

        if (originalParent != null)
        {
            LayoutElement layoutElement = originalParent.GetComponent<LayoutElement>();
            if (layoutElement != null)
            {
                currentSize = new Vector2(layoutElement.preferredWidth, layoutElement.preferredHeight);
            }
            else
            {
                RectTransform parentRect = originalParent as RectTransform;
                if (parentRect != null)
                {
                    currentSize = parentRect.rect.size;
                }
                else
                {
                    currentSize = rectTransform.rect.size;
                }
            }
        }
        else
        {
            currentSize = rectTransform.rect.size;
        }

        Vector2 dragSize = new Vector2(
            currentSize.x * widthMultiplier,
            currentSize.y * heightMultiplier
        );

        Vector3 worldPosition = rectTransform.position;

        transform.SetParent(dragParent, false);

        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);

        rectTransform.sizeDelta = dragSize;
        rectTransform.anchoredPosition = Vector2.zero;

        rectTransform.localScale = Vector3.one;
        rectTransform.localRotation = Quaternion.identity;

        rectTransform.position = worldPosition;

        gameObject.SetActive(true);
    }

    public void PlaceOnCell(RectTransform cellTransform, Vector2 cellSize)
    {
        rectTransform.SetParent(cellTransform, false);

        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);

        rectTransform.anchoredPosition = Vector2.zero;
        rectTransform.localRotation = Quaternion.identity;
        rectTransform.localScale = Vector3.one;

        rectTransform.sizeDelta = cellSize;

        Canvas.ForceUpdateCanvases();

        SetRaycastTarget(false);
        SetBlocksRaycasts(false);
        if (healthBarContainer != null)
        {
            healthBarContainer.gameObject.SetActive(true);
        }

        gameObject.SetActive(true);
    }

    public void ReturnToHand()
    {
        if (originalParent != null)
        {
            transform.SetParent(originalParent, false);
            transform.SetSiblingIndex(originalSiblingIndex);

            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.sizeDelta = Vector2.zero;
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.localScale = Vector3.one;

            SetAlpha(1f);
            SetBlocksRaycasts(true);
            SetRaycastTarget(true);

            if (healthBarContainer != null)
            {
                healthBarContainer.gameObject.SetActive(false);
            }

            gameObject.SetActive(true);

            Canvas.ForceUpdateCanvases();
        }
    }

    public IEnumerator PlaySummonFadeOut(float duration = 0.5f)
    {
        Color startColor = cardImage.color;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            float alpha = Mathf.Lerp(1f, 0f, t);
            cardImage.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            float scale = Mathf.Lerp(1f, 0.8f, t);
            rectTransform.localScale = Vector3.one * scale;

            yield return null;
        }

        cardImage.color = new Color(startColor.r, startColor.g, startColor.b, 0f);
        rectTransform.localScale = Vector3.one * 0.8f;
    }

    public void HideCard()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        if (cardImage != null)
        {
            cardImage.raycastTarget = false;
        }

        if (healthBarContainer != null)
        {
            healthBarContainer.gameObject.SetActive(false);
        }
        if (elixirText != null)
        {
            elixirText.enabled = false;
        }
    }

    public void FadeOut(float duration)
    {
        if (cardImage != null)
        {
            StartCoroutine(FadeOutCoroutine(duration));
        }
    }

    private IEnumerator FadeOutCoroutine(float duration)
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
        }

        Color startColor = cardImage.color;
        startColor.a = 1f;
        cardImage.color = startColor;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            float alpha = Mathf.Lerp(1f, 0f, t);
            cardImage.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            float scale = Mathf.Lerp(1f, 0.85f, t);
            rectTransform.localScale = Vector3.one * scale;

            yield return null;
        }

        cardImage.color = new Color(startColor.r, startColor.g, startColor.b, 0f);
        rectTransform.localScale = Vector3.one * 0.85f;
    }
}