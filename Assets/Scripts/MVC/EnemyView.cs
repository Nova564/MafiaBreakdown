using UnityEngine;
using UnityEngine.UI;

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

    private GridController gridController;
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
        if (rectTransform == null)
            return;

        Vector3 scale = rectTransform.localScale;
        scale.x = Mathf.Abs(scale.x) * (flipVertical ? -1f : 1f);
        rectTransform.localScale = scale;
    }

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
                healthBarFill.color = Color.green;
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
            healthBarFill.color = Color.green;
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

    public void Initialize(EnemyData enemyData, GridController grid = null, float sizeMult = 0.9f)
    {
        gridController = grid;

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

        SetHealthPercent(1f);

        if (gridController != null)
        {
            Vector2 cellSize = gridController.Model.CellSize;
            rectTransform.sizeDelta = new Vector2(
                cellSize.x * enemyData.widthMultiplier,
                cellSize.y * enemyData.heightMultiplier
            );
        }
    }

    public void SetPosition(Vector2 position)
    {
        rectTransform.anchoredPosition = position;
    }

    public Vector2 GetPosition()
    {
        return rectTransform.anchoredPosition;
    }

    public void SetHealthPercent(float percent)
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = Mathf.Clamp01(percent);
            if (percent > 0.5f)
                healthBarFill.color = Color.green;
            else if (percent > 0.25f)
                healthBarFill.color = Color.yellow;
            else
                healthBarFill.color = Color.red;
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

    private System.Collections.IEnumerator HitFlashCoroutine()
    {
        if (enemyImage == null) yield break;

        // pulsation rapide vers le rouge
        float elapsed = 0f;
        Color startColor = enemyImage.color;

        // flash rouge
        while (elapsed < hitFlashDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / hitFlashDuration;
            enemyImage.color = Color.Lerp(startColor, hitColor, t);
            yield return null;
        }

        // couleur originale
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

    public void FadeOut(float duration)
    {
        if (enemyImage != null)
        {
            StartCoroutine(FadeOutCoroutine(duration));
        }
    }

    private System.Collections.IEnumerator FadeOutCoroutine(float duration)
    {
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