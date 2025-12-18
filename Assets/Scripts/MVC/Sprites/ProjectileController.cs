using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ProjectileController : MonoBehaviour
{
    private RectTransform rectTransform;
    private Image projectileImage;
    private Vector3 targetPosition;
    private float speed;
    private float damage;
    private EnemyController targetEnemy;
    private System.Action<EnemyController, float> onHit;

    public void Initialize(Sprite projectileSprite, Vector3 startPos, Vector3 targetPos, EnemyController target, float projectileSpeed, float projectileDamage, System.Action<EnemyController, float> hitCallback)
    {
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
            rectTransform = gameObject.AddComponent<RectTransform>();

        projectileImage = GetComponent<Image>();
        if (projectileImage == null)
            projectileImage = gameObject.AddComponent<Image>();

        projectileImage.sprite = projectileSprite;
        projectileImage.raycastTarget = false;

        rectTransform.anchoredPosition = startPos;
        targetPosition = targetPos;
        targetEnemy = target;
        speed = projectileSpeed;
        damage = projectileDamage;
        onHit = hitCallback;

        Vector3 direction = targetPosition - startPos;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rectTransform.rotation = Quaternion.Euler(0, 0, angle);

        StartCoroutine(MoveToTarget());
    }

    private IEnumerator MoveToTarget()
    {
        Vector3 startPos = rectTransform.anchoredPosition;
        float distance = Vector3.Distance(startPos, targetPosition);
        float duration = distance / speed;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            if (targetEnemy != null && targetEnemy.View != null)
            {
                targetPosition = targetEnemy.View.RectTransform.anchoredPosition;
            }

            rectTransform.anchoredPosition = Vector3.Lerp(startPos, targetPosition, t);
            yield return null;
        }

        if (targetEnemy != null && targetEnemy.Model.IsAlive)
        {
            onHit?.Invoke(targetEnemy, damage);
        }

        Destroy(gameObject);
    }
}