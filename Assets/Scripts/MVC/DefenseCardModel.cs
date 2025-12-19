using System;
using UnityEngine;

public class DefenseCardModel
{
    private CardData cardData;
    private int slotIndex;
    private bool isPlaced;
    private bool isDragging;
    private bool isHovering;
    private bool hasPlayedSpawnAnimation;
    private float currentHealth;
    private bool isDestroyed;
    private int row;
    private int column;

    // Drag state data
    private Transform originalParent;
    private int originalSiblingIndex;
    private Vector2 originalSize;
    private Vector2 dragSize;

    public CardData CardData => cardData;
    public int SlotIndex => slotIndex;
    public bool IsPlaced => isPlaced;
    public bool IsDragging => isDragging;
    public bool IsHovering => isHovering;
    public bool HasPlayedSpawnAnimation => hasPlayedSpawnAnimation;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => cardData.maxHealth;
    public float HealthPercent => currentHealth / MaxHealth;
    public bool IsDestroyed => isDestroyed;
    public int Row => row;
    public int Column => column;

    // Drag data accessors
    public Transform OriginalParent => originalParent;
    public int OriginalSiblingIndex => originalSiblingIndex;
    public Vector2 OriginalSize => originalSize;
    public Vector2 DragSize => dragSize;

    public event Action<bool> OnPlacedStateChanged;
    public event Action<bool> OnDraggingStateChanged;
    public event Action<bool> OnHoveringStateChanged;
    public event Action<float> OnHealthChanged;
    public event Action OnDestroyed;

    public DefenseCardModel(CardData data, int slot)
    {
        cardData = data;
        slotIndex = slot;
        isPlaced = false;
        isDragging = false;
        isHovering = false;
        hasPlayedSpawnAnimation = false;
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

    public void SetHovering(bool hovering)
    {
        if (isHovering != hovering)
        {
            isHovering = hovering;
            OnHoveringStateChanged?.Invoke(isHovering);
        }
    }

    public void MarkSpawnAnimationPlayed()
    {
        hasPlayedSpawnAnimation = true;
    }

    public void StoreDragOrigin(Transform parent, int siblingIndex, Vector2 size)
    {
        originalParent = parent;
        originalSiblingIndex = siblingIndex;
        originalSize = size;
    }

    public void CalculateDragSize(float widthMultiplier, float heightMultiplier)
    {
        dragSize = new Vector2(
            originalSize.x * widthMultiplier,
            originalSize.y * heightMultiplier
        );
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

    public Color GetHealthBarColor()
    {
        if (HealthPercent > 0.75f)
            return Color.cyan;
        else if (HealthPercent > 0.5f)
            return Color.green;
        else if (HealthPercent > 0.25f)
            return Color.yellow;
        else
            return Color.red;
    }

    public bool ShouldShowHealthBar()
    {
        return HealthPercent < 1f && !isDestroyed;
    }

    private void Destroy()
    {
        isDestroyed = true;
        OnDestroyed?.Invoke();
        Debug.Log($"[DefenseCardModel] {cardData.cardName} a ete detruite");
    }
}