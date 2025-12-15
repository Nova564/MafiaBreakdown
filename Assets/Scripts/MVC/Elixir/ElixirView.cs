using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ElixirView : MonoBehaviour
{
    [Header("Chips")]
    [SerializeField] private Transform chipsContainer;
    [SerializeField] private Image chipPrefab;
    [SerializeField] private Sprite chipSprite;
    [SerializeField] private float stackOffsetX = 10f;
    [SerializeField] private float stackOffsetY = 0f;

    private readonly List<Image> chips = new();

    public void SetElixir(int current, int max)
    {
        EnsureChips(max);

        for (int i = 0; i < chips.Count; i++)
        {
            chips[i].gameObject.SetActive(i < current);
        }
    }

    private void EnsureChips(int max)
    {
        if (chipsContainer == null || chipPrefab == null)
            return;

        while (chips.Count > max)
        {
            var last = chips[^1];
            chips.RemoveAt(chips.Count - 1);

            if (last != null)
                Destroy(last.gameObject);
        }

        while (chips.Count < max)
        {
            Image chip = Instantiate(chipPrefab, chipsContainer);
            chip.sprite = chipSprite != null ? chipSprite : chip.sprite;

            RectTransform rt = chip.rectTransform;
            rt.anchoredPosition = new Vector2(stackOffsetX * chips.Count, stackOffsetY * chips.Count);

            chips.Add(chip);
        }
    }
}