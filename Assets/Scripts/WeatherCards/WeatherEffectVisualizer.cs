using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeatherEffectVisualizer : MonoBehaviour
{
    private static WeatherEffectVisualizer instance;
    public static WeatherEffectVisualizer Instance => instance;

    private Dictionary<EnemyController, List<GameObject>> activeEffects = new Dictionary<EnemyController, List<GameObject>>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public GameObject AttachEffectToEnemy(EnemyController enemy, WeatherCardsData weatherData, float duration)
    {
        if (enemy == null || weatherData == null) return null;

        GameObject effectObject = null;

        if (weatherData.effectPrefab != null)
        {
            effectObject = Instantiate(weatherData.effectPrefab, enemy.View.RectTransform);

            RectTransform effectRect = effectObject.GetComponent<RectTransform>();
            if (effectRect != null)
            {
                effectRect.anchorMin = new Vector2(0.5f, 0.5f);
                effectRect.anchorMax = new Vector2(0.5f, 0.5f);
                effectRect.pivot = new Vector2(0.5f, 0.5f);
                effectRect.anchoredPosition = Vector2.zero;
                effectRect.localScale = Vector3.one;
            }
        }
        else if (weatherData.effectSprite != null)
        {
            effectObject = CreateSpriteEffect(enemy, weatherData);
        }

        if (effectObject != null)
        {
            TrackEffect(enemy, effectObject);
            StartCoroutine(RemoveEffectAfterDuration(enemy, effectObject, duration));

        }

        return effectObject;
    }

    private GameObject CreateSpriteEffect(EnemyController enemy, WeatherCardsData weatherData)
    {
        GameObject effectObj = new GameObject($"WeatherEffect_{weatherData.effectType}");
        effectObj.transform.SetParent(enemy.View.RectTransform, false);

        RectTransform rect = effectObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = enemy.View.RectTransform.sizeDelta;
        rect.localScale = Vector3.one;

        UnityEngine.UI.Image image = effectObj.AddComponent<UnityEngine.UI.Image>();
        image.sprite = weatherData.effectSprite;
        image.raycastTarget = false;

        if (weatherData.animationSprites != null && weatherData.animationSprites.Length > 0)
        {
            WeatherEffectAnimator animator = effectObj.AddComponent<WeatherEffectAnimator>();
            animator.Initialize(weatherData.animationSprites, weatherData.animationSpeed);
        }

        return effectObj;
    }

    private IEnumerator RemoveEffectAfterDuration(EnemyController enemy, GameObject effect, float duration)
    {
        yield return new WaitForSeconds(duration);

        if (effect != null)
        {
            UntrackEffect(enemy, effect);
            Destroy(effect);
        }
    }

    public void RemoveAllEffectsFromEnemy(EnemyController enemy)
    {
        if (enemy == null || !activeEffects.ContainsKey(enemy)) return;

        List<GameObject> effects = activeEffects[enemy];
        foreach (var effect in effects)
        {
            if (effect != null)
            {
                Destroy(effect);
            }
        }

        activeEffects.Remove(enemy);
    }

    private void TrackEffect(EnemyController enemy, GameObject effect)
    {
        if (!activeEffects.ContainsKey(enemy))
        {
            activeEffects[enemy] = new List<GameObject>();
        }
        activeEffects[enemy].Add(effect);
    }

    private void UntrackEffect(EnemyController enemy, GameObject effect)
    {
        if (activeEffects.ContainsKey(enemy))
        {
            activeEffects[enemy].Remove(effect);
            if (activeEffects[enemy].Count == 0)
            {
                activeEffects.Remove(enemy);
            }
        }
    }

    private void OnDestroy()
    {
        foreach (var effects in activeEffects.Values)
        {
            foreach (var effect in effects)
            {
                if (effect != null)
                {
                    Destroy(effect);
                }
            }
        }
        activeEffects.Clear();
    }
}