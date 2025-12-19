using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EnemyView : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Image enemyImage;
    [SerializeField] private Image healthBarFill;
    [SerializeField] private RectTransform healthBarContainer;
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private Animator animator;
    [SerializeField] private bool flipVertical = false;

    [Header("Hit Feedback")]
    [SerializeField] private Color hitColor = new Color(1f, 0.2f, 0.2f, 1f);
    [SerializeField] private float hitFlashDuration = 0.15f;

    private Color originalColor;
    private Coroutine hitFlashCoroutine;

    public RectTransform RectTransform => rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
            rectTransform.localScale = Vector3.one;

        animator = GetComponent<Animator>();
        if (enemyImage == null)
        {
            enemyImage = GetComponent<Image>();
            if (enemyImage == null)
            {
                enemyImage = gameObject.AddComponent<Image>();
            }
        }
        enemyImage.preserveAspect = true;
        ApplyFlip();
        SetupHealthBar();
    }

    private void ApplyFlip()
    {
        if (rectTransform == null) return;

        Vector3 scale = rectTransform.localScale;
        scale.x = Mathf.Abs(scale.x) * (flipVertical ? -1f : 1f);
        rectTransform.localScale = scale;
    }
    //techniquement juste du visuel..
    private void SetupHealthBar()
    {
        if (healthBarContainer != null && healthBarFill == null)
        {
            Transform existingFill = healthBarContainer.Find("Fill");
            if (existingFill != null)
                healthBarFill = existingFill.GetComponent<Image>();

            if (healthBarFill == null)
            {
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
            }
        }

        if (healthBarContainer == null)
        {
            GameObject healthBarObj = new GameObject("HealthBar");
            healthBarObj.transform.SetParent(transform);

            healthBarContainer = healthBarObj.AddComponent<RectTransform>();
            healthBarContainer.anchorMin = new Vector2(0, 1);
            healthBarContainer.anchorMax = new Vector2(1, 1);
            healthBarContainer.pivot = new Vector2(0.5f, 0);
            healthBarContainer.anchoredPosition = new Vector2(0, 5);
            healthBarContainer.sizeDelta = new Vector2(0, 5);
            healthBarContainer.localScale = Vector3.one;

            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(healthBarContainer);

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
        }
    }

    public void Initialize(EnemyData enemyData, Vector2 calculatedSize)
    {
        if (enemyImage != null)
        {
            if (enemyData.enemySprite != null)
            {
                enemyImage.sprite = enemyData.enemySprite;
                enemyImage.color = Color.white;
                enemyImage.preserveAspect = true;
                originalColor = Color.white;
            }
            else
            {
                enemyImage.sprite = null;
                enemyImage.color = enemyData.enemyColor;
                originalColor = enemyData.enemyColor;
            }
        }

        SetSize(calculatedSize);
        UpdateHealthBar(1f, Color.green);
    }

    public void SetSize(Vector2 size)
    {
        if (rectTransform != null)
        {
            rectTransform.sizeDelta = size;
        }
    }

    public void SetPosition(Vector2 position)
    {
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = position;
        }
    }

    public Vector2 GetPosition()
    {
        return rectTransform != null ? rectTransform.anchoredPosition : Vector2.zero;
    }

    public void UpdateHealthBar(float percent, Color color)
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = Mathf.Clamp01(percent);
            healthBarFill.color = color;
        }
    }

    public void PlayHitFeedback()
    {
        if (hitFlashCoroutine != null)
        {
            StopCoroutine(hitFlashCoroutine);
        }
        hitFlashCoroutine = StartCoroutine(HitFlashCoroutine());
    }

    private IEnumerator HitFlashCoroutine()
    {
        if (enemyImage == null) yield break;

        Color startColor = enemyImage.color;

        // Flash  rouge
        float elapsed = 0f;
        while (elapsed < hitFlashDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / hitFlashDuration;
            enemyImage.color = Color.Lerp(startColor, hitColor, t);
            yield return null;
        }

        // original couleur
        elapsed = 0f;
        while (elapsed < hitFlashDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / hitFlashDuration;
            enemyImage.color = Color.Lerp(hitColor, originalColor, t);
            yield return null;
        }

        enemyImage.color = originalColor;
        hitFlashCoroutine = null;
    }

    public void PlayIdleAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Idle");
    }

    public void SetWalking(bool isWalking)
    {
        if (animator != null)
            animator.SetBool("walk", isWalking);
    }

    public void PlayAttackAnimation()
    {
        if (animator != null)
            animator.SetTrigger("attack");
    }

    public void PlayDeathAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Death");
    }

    public void SetColor(Color color)
    {
        if (enemyImage != null)
        {
            enemyImage.color = color;
            originalColor = color;
        }
    }

    public void AnimateFadeOut(float duration)
    {
        StartCoroutine(FadeOutCoroutine(duration));
    }

    private IEnumerator FadeOutCoroutine(float duration)
    {
        if (enemyImage == null) yield break;

        Color startColor = enemyImage.color;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            enemyImage.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        enemyImage.color = new Color(startColor.r, startColor.g, startColor.b, 0f);
    }
}