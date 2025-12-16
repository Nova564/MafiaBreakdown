using UnityEngine;
using UnityEngine.UI;

public class EnemyView : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Image enemyImage;
    [SerializeField] private Image healthBarFill;
    [SerializeField] private RectTransform healthBarContainer;

    private RectTransform rectTransform;
    private Animator animator;
    private GridController gridController;
    private float sizeMultiplier = 0.9f;

    public RectTransform RectTransform => rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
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

        SetupHealthBar();
    }

    private void Update()
    {
        if (gridController != null)
        {
            Vector2 cellSize = gridController.View.CellSize;
            Vector2 targetSize = cellSize * sizeMultiplier;

            if (rectTransform.sizeDelta != targetSize)
            {
                rectTransform.sizeDelta = targetSize;
            }
        }
    }

    private void SetupHealthBar()
    {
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

            //GameObject bgObj = new GameObject("Background");
            //bgObj.transform.SetParent(healthBarContainer);
            
            //Image bg = bgObj.AddComponent<Image>();
            //bg.color = Color.red;

            //RectTransform bgRect = bg.rectTransform;
            //bgRect.anchorMin = Vector2.zero;
            //bgRect.anchorMax = Vector2.one;
            //bgRect.sizeDelta = Vector2.zero;
            //bgRect.localScale = Vector3.one;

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
        sizeMultiplier = sizeMult;

        if (enemyImage != null)
        {
            if (enemyData.enemySprite != null)
            {
                enemyImage.sprite = enemyData.enemySprite;
                enemyImage.color = Color.white;
                enemyImage.preserveAspect = true;
            }
            else
            {
                enemyImage.sprite = null;
                enemyImage.color = enemyData.enemyColor;
            }
        }

        SetHealthPercent(1f);

        if (gridController != null)
        {
            Vector2 cellSize = gridController.View.CellSize;
            rectTransform.sizeDelta = cellSize * sizeMultiplier;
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

    public void PlayIdleAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Idle");
    }

    public void PlayWalkAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Walk");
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

    public void SetColor(Color color)
    {
        if (enemyImage != null)
            enemyImage.color = color;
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