using System;
using UnityEngine;

public class DefenseCardModel
{
    private CardData cardData;
    private int slotIndex;
    private bool isPlaced;
    private bool isDragging;
    private float currentHealth;
    private bool isDestroyed;
    private int row;
    private int column;

    public CardData CardData => cardData;
    public int SlotIndex => slotIndex;
    public bool IsPlaced => isPlaced;
    public bool IsDragging => isDragging;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => cardData.maxHealth;
    public float HealthPercent => currentHealth / MaxHealth;
    public bool IsDestroyed => isDestroyed;
    public int Row => row;
    public int Column => column;

    public event Action<bool> OnPlacedStateChanged;
    public event Action<bool> OnDraggingStateChanged;
    public event Action<float> OnHealthChanged;
    public event Action OnDestroyed;

    public DefenseCardModel(CardData data, int slot)
    {
        cardData = data;
        slotIndex = slot;
        isPlaced = false;
        isDragging = false;
        currentHealth = data.maxHealth;
        isDestroyed = false;
        row = -1;
        column = -1;
    }

    public void SetPlaced(bool placed, int defenseRow = -1, int defenseColumn = -1)
    {
        if (isPlaced != placed)
        {
            isPlaced = placed;
            row = defenseRow;
            column = defenseColumn;
            OnPlacedStateChanged?.Invoke(isPlaced);
        }
    }

    public void SetDragging(bool dragging)
    {
        if (isDragging != dragging)
        {
            isDragging = dragging;
            OnDraggingStateChanged?.Invoke(isDragging);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDestroyed) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        OnHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0)
        {
            Destroy();
        }
    }

    private void Destroy()
    {
        isDestroyed = true;
        OnDestroyed?.Invoke();
        Debug.Log($"[DefenseCardModel] {cardData.cardName} a ete detruite");
    }
}