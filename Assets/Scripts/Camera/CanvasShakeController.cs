using System.Collections;
using UnityEngine;

public class CanvasShakeController : MonoBehaviour
{
    [Header("Shake Settings")]
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private float strength = 30f;
    [SerializeField] private AnimationCurve curve = AnimationCurve.EaseInOut(0, 1, 1, 0);

    [Header("Target")]
    [SerializeField] private RectTransform shakeTarget;

    private Vector2 originalPosition;
    private bool isShaking;

    private void Start()
    {
        if (shakeTarget != null)
        {
            originalPosition = shakeTarget.anchoredPosition;
        }
    }

    [ContextMenu("Test Shake")]
    public void TestShake()
    {
        TriggerShake();
    }

    public void TriggerShake()
    {
        if (shakeTarget == null || isShaking) return;
        StartCoroutine(ShakeCoroutine(duration, strength));
    }

    public void TriggerShake(float customDuration, float customStrength)
    {
        if (shakeTarget == null || isShaking) return;
        StartCoroutine(ShakeCoroutine(customDuration, customStrength));
    }

    private IEnumerator ShakeCoroutine(float shakeDuration, float shakeStrength)
    {
        isShaking = true;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;
            float strength = curve.Evaluate(elapsed / shakeDuration) * shakeStrength;
            Vector2 offset = Random.insideUnitCircle * strength;
            shakeTarget.anchoredPosition = originalPosition + offset;
            yield return null;
        }

        shakeTarget.anchoredPosition = originalPosition;
        isShaking = false;
    }

    private void OnDisable()
    {
        if (shakeTarget != null)
        {
            shakeTarget.anchoredPosition = originalPosition;
        }
    }
}