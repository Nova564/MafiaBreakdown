using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DefenseCardView : MonoBehaviour
{
    [SerializeField] private Image cardImage;
    [SerializeField] private Image healthBarFill;
    [SerializeField] private RectTransform healthBarContainer;
    [SerializeField] private TextMeshProUGUI elixirText;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    public RectTransform RectTransform => rectTransform;
    public CanvasGroup CanvasGroup => canvasGroup;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        rectTransform.localScale = Vector3.one;

        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (cardImage == null)
            cardImage = GetComponent<Image>();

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

    public void Initialize(CardData cardData)
    {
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

    public void UpdateHealthBar(float percent, Color color, bool visible)
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = Mathf.Clamp01(percent);
            healthBarFill.color = color;
        }

        if (healthBarContainer != null)
        {
            healthBarContainer.gameObject.SetActive(visible);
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

    public void SetInteractable(bool interactable)
    {
        if (canvasGroup != null)
        {
            canvasGroup.interactable = interactable;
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

    public void SetScale(Vector3 scale)
    {
        rectTransform.localScale = scale;
    }

    public void SetParent(Transform parent, bool worldPositionStays = true)
    {
        transform.SetParent(parent, worldPositionStays);
        rectTransform.localScale = Vector3.one;
    }

    public void SetSiblingIndex(int index)
    {
        transform.SetSiblingIndex(index);
    }

    public void SetAnchors(Vector2 min, Vector2 max, Vector2 pivot)
    {
        rectTransform.anchorMin = min;
        rectTransform.anchorMax = max;
        rectTransform.pivot = pivot;
    }

    public void SetAnchoredPosition(Vector2 position)
    {
        rectTransform.anchoredPosition = position;
    }

    public void SetRotation(Quaternion rotation)
    {
        rectTransform.localRotation = rotation;
    }

    public void SetActive(bool active)
    {
        gameObject.SetActive(active);
    }

    public void ForceCanvasUpdate()
    {
        Canvas.ForceUpdateCanvases();
    }

    public void SetElixirTextEnabled(bool enabled)
    {
        if (elixirText != null)
        {
            elixirText.enabled = enabled;
        }
    }

    public IEnumerator AnimateFadeOut(float duration, Vector3 startScale, Vector3 endScale)
    {
        Color startColor = cardImage.color;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            float alpha = Mathf.Lerp(1f, 0f, t);
            cardImage.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            float scale = Mathf.Lerp(startScale.x, endScale.x, t);
            rectTransform.localScale = Vector3.one * scale;

            yield return null;
        }

        cardImage.color = new Color(startColor.r, startColor.g, startColor.b, 0f);
        rectTransform.localScale = endScale;
    }
}