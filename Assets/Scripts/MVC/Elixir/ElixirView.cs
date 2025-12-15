using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ElixirView : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image fillImage;
    [SerializeField] private TMP_Text valueText;

    public void SetElixir(int current, int max)
    {
        float percent = (max <= 0) ? 0f : (float)current / max;

        if (fillImage != null)
            fillImage.fillAmount = Mathf.Clamp01(percent);

        if (valueText != null)
            valueText.text = $"{current}/{max}";
    }
}