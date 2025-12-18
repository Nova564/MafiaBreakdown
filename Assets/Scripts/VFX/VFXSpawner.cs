using UnityEngine;

public static class VFXSpawner
{
    public static GameObject SpawnUIEffect(GameObject effectPrefab, RectTransform sourceRect, Transform parent, float duration = 2f)
    {
        if (effectPrefab == null) return null;

        GameObject effect = Object.Instantiate(effectPrefab, parent);
        RectTransform effectRect = effect.GetComponent<RectTransform>();

        if (effectRect != null)
        {
            effectRect.anchorMin = new Vector2(0.5f, 0.5f);
            effectRect.anchorMax = new Vector2(0.5f, 0.5f);
            effectRect.pivot = new Vector2(0.5f, 0.5f);
            effectRect.anchoredPosition = Vector2.zero;
            effectRect.sizeDelta = sourceRect.sizeDelta;
            effectRect.localScale = Vector3.one;
        }
        else
        {
            effect.transform.position = sourceRect.position;
        }

        Object.Destroy(effect, duration);
        return effect;
    }

    public static GameObject SpawnEffect(GameObject effectPrefab, Vector3 worldPosition, Transform parent = null, float duration = 2f)
    {
        if (effectPrefab == null) return null;

        GameObject effect = Object.Instantiate(effectPrefab, parent);
        effect.transform.position = worldPosition;

        Object.Destroy(effect, duration);
        return effect;
    }
}