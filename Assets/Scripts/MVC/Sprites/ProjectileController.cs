using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ProjectileController : MonoBehaviour
{
    private RectTransform rectTransform;
    private Image projectileImage;
    private EnemyController targetEnemy;
    private float speed;
    private float damage;
    private System.Action<EnemyController, float> onHit;

    public void Initialize(
        Sprite projectileSprite,
        Vector2 projectileSize,
        Vector2 startPos,
        EnemyController target,
        float projectileSpeed,
        float projectileDamage,
        System.Action<EnemyController, float> hitCallback)
    {
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
            rectTransform = gameObject.AddComponent<RectTransform>();

        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.sizeDelta = projectileSize * 2f;
        rectTransform.anchoredPosition = startPos;
        rectTransform.localScale = Vector3.one;

        projectileImage = GetComponent<Image>();
        if (projectileImage == null)
            projectileImage = gameObject.AddComponent<Image>();

        projectileImage.sprite = projectileSprite;
        projectileImage.raycastTarget = false;
        projectileImage.preserveAspect = true;
        projectileImage.color = Color.white;

        targetEnemy = target;
        speed = projectileSpeed;
        damage = projectileDamage;
        onHit = hitCallback;

        StartCoroutine(MoveToTarget());
    }

    private IEnumerator MoveToTarget()
    {
        float maxTime = 10f;
        float elapsed = 0f;

        while (elapsed < maxTime)
        {
            elapsed += Time.deltaTime;

            rectTransform.anchoredPosition += Vector2.right * speed * Time.deltaTime;

            if (targetEnemy != null && targetEnemy.View != null && targetEnemy.View.RectTransform != null)
            {
                Vector2 targetPos = targetEnemy.View.RectTransform.anchoredPosition;
                Vector2 currentPos = rectTransform.anchoredPosition;

                float distance = Mathf.Abs(targetPos.x - currentPos.x);

                if (distance < 30f)
                {
                    if (targetEnemy.Model != null && targetEnemy.Model.IsAlive)
                    {
                        onHit?.Invoke(targetEnemy, damage);
                    }
                    Destroy(gameObject);
                    yield break;
                }
            }

            yield return null;
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        targetEnemy = null;
        onHit = null;
    }
}