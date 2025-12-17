using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DefenseSpriteView : MonoBehaviour
{
    private Image spriteImage;
    private Image healthBarFill;
    private RectTransform healthBarContainer;
    private RectTransform rectTransform;
    private Animator animator;

    public RectTransform RectTransform => rectTransform;

    public void Initialize(CardData cardData, Vector2 size)
    {
        rectTransform = GetComponent<RectTransform>();

        // Get or create the sprite image
        spriteImage = GetComponent<Image>();
        if (spriteImage == null)
        {
            spriteImage = gameObject.AddComponent<Image>();
        }

        // Set the defense sprite
        if (cardData.defenseSprite != null)
        {
            spriteImage.sprite = cardData.defenseSprite;
        }
        else if (cardData.cardSprite != null)
        {
            spriteImage.sprite = cardData.cardSprite;
        }

        spriteImage.color = cardData.defenseColor;
        spriteImage.raycastTarget = false;

        animator = GetComponent<Animator>();

        SetupHealthBar();
        rectTransform.sizeDelta = size;
        SetHealthPercent(1f);
    }

    private void SetupHealthBar()
    {
        // Check if health bar already exists (from DefenseCardView)
        Transform existingHealthBar = transform.Find("HealthBar");
        if (existingHealthBar != null)
        {
            healthBarContainer = existingHealthBar.GetComponent<RectTransform>();
            healthBarFill = existingHealthBar.Find("Fill")?.GetComponent<Image>();

            if (healthBarContainer != null)
            {
                healthBarContainer.gameObject.SetActive(true);
            }
            return;
        }

        // Create new health bar if it doesn't exist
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
    }

    public IEnumerator PlaySpawnAnimation(float duration = 0.3f)
    {
        spriteImage.color = new Color(spriteImage.color.r, spriteImage.color.g, spriteImage.color.b, 0f);
        rectTransform.localScale = Vector3.zero;

        float elapsed = 0f;
        Color targetColor = spriteImage.color;
        targetColor.a = 1f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);

            spriteImage.color = Color.Lerp(
                new Color(targetColor.r, targetColor.g, targetColor.b, 0f),
                targetColor,
                t
            );
            rectTransform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t);

            yield return null;
        }

        spriteImage.color = targetColor;
        rectTransform.localScale = Vector3.one;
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
        }
    }

    public void PlayIdleAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Idle");
    }

    public void PlayAttackAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Attack");
    }

    public void PlayDeathAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Death");
    }

    public IEnumerator PlayDeathSequence(float fadeOutDuration)
    {
        if (healthBarContainer != null)
        {
            healthBarContainer.gameObject.SetActive(false);
        }

        PlayDeathAnimation();

        yield return FadeOutCoroutine(fadeOutDuration);
    }

    public void FadeOut(float duration)
    {
        StartCoroutine(FadeOutCoroutine(duration));
    }

    private IEnumerator FadeOutCoroutine(float duration)
    {
        if (spriteImage == null) yield break;

        Color startColor = spriteImage.color;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            float alpha = Mathf.Lerp(1f, 0f, t);
            spriteImage.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            float scale = Mathf.Lerp(1f, 0.85f, t);
            rectTransform.localScale = Vector3.one * scale;

            yield return null;
        }

        spriteImage.color = new Color(startColor.r, startColor.g, startColor.b, 0f);
        rectTransform.localScale = Vector3.one * 0.85f;
    }
}