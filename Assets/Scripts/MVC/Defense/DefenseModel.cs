using System;
using UnityEngine;

public class DefenseModel
{
    private CardData cardData;
    private float currentHealth;
    private bool isDestroyed;

    public CardData CardData => cardData;
    public float CurrentHealth => currentHealth;

    public float HealthPercent
    {
        get
        {
            float max = Mathf.Max(1f, cardData != null ? cardData.maxHealth : 1f);
            return Mathf.Clamp01(currentHealth / max);
        }
    }

    public event Action<float> OnHealthChanged;
    public event Action OnDestroyed;

    public DefenseModel(CardData cardData)
    {
        this.cardData = cardData;
        currentHealth = Mathf.Max(1f, cardData != null ? cardData.maxHealth : 1f);
        OnHealthChanged?.Invoke(currentHealth);
    }

    public void TakeDamage(float amount)
    {
        if (isDestroyed)
            return;

        currentHealth = Mathf.Max(0f, currentHealth - Mathf.Max(0f, amount));
        OnHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0f)
            Destroy();
    }

    private void Destroy()
    {
        isDestroyed = true;
        OnDestroyed?.Invoke();
    }
}