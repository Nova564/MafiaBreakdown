using System;
using UnityEngine;

public class EnemyModel
{
    private EnemyData enemyData;
    private int rowIndex;
    private float currentHealth;
    private bool isAlive;
    private bool isMoving;
    private bool isAttacking;
    private DefenseCardController targetDefense;
    private float currentSpeed;

    public EnemyData EnemyData => enemyData;
    public int RowIndex => rowIndex;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => enemyData.maxHealth;
    public float HealthPercent => currentHealth / MaxHealth;
    public bool IsAlive => isAlive;
    public bool IsMoving => isMoving;
    public bool IsAttacking => isAttacking;
    public DefenseCardController TargetDefense => targetDefense;
    public float CurrentSpeed => currentSpeed;

    public event Action<float> OnHealthChanged;
    public event Action OnDeath;
    public event Action<bool> OnMovementChanged;
    public event Action<bool> OnAttackStateChanged;
    public event Action<DefenseCardController> OnTargetChanged;
    public event Action<float> OnSpeedChanged;
    public event Action OnReachedBase;

    public EnemyModel(EnemyData data, int row)
    {
        enemyData = data;
        rowIndex = row;
        currentHealth = data.maxHealth;
        isAlive = true;
        isMoving = true;
        isAttacking = false;
        targetDefense = null;
        currentSpeed = data.moveSpeed;
    }

    public void TakeDamage(float damage)
    {
        if (!isAlive) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        OnHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (!isAlive) return;

        currentHealth += amount;
        currentHealth = Mathf.Min(MaxHealth, currentHealth);

        OnHealthChanged?.Invoke(currentHealth);
    }

    public void SetMoving(bool moving)
    {
        if (isMoving != moving)
        {
            isMoving = moving;
            OnMovementChanged?.Invoke(isMoving);
        }
    }

    public void SetAttacking(bool attacking)
    {
        if (isAttacking != attacking)
        {
            isAttacking = attacking;
            OnAttackStateChanged?.Invoke(isAttacking);
        }
    }

    public void SetTarget(DefenseCardController defense)
    {
        if (targetDefense != defense)
        {
            targetDefense = defense;
            OnTargetChanged?.Invoke(targetDefense);
        }
    }

    public void SetSpeed(float speed)
    {
        float previousSpeed = currentSpeed;
        currentSpeed = Mathf.Max(0f, speed);

        if (!Mathf.Approximately(previousSpeed, currentSpeed))
        {
            OnSpeedChanged?.Invoke(currentSpeed);
        }
    }

    public void ResetSpeed()
    {
        SetSpeed(enemyData.moveSpeed);
    }

    public void MultiplySpeed(float multiplier)
    {
        SetSpeed(currentSpeed * multiplier);
    }

    public Color GetHealthBarColor()
    {
        if (HealthPercent > 0.5f)
            return Color.green;
        else if (HealthPercent > 0.25f)
            return Color.yellow;
        else
            return Color.red;
    }

    public float CalculateSafetyMargin(float deltaTime)
    {
        return currentSpeed * deltaTime * 3f;
    }

    public bool ShouldAttackTarget(float horizontalDistance, float signedDistance, float attackRange, float safetyMargin)
    {
        float effectiveRange = attackRange + safetyMargin;
        return signedDistance < 0 && horizontalDistance <= effectiveRange;
    }

    public bool ShouldStopAttacking(float signedDistance, float horizontalDistance, float attackRange)
    {
        return signedDistance >= 0 || horizontalDistance > attackRange * 1.5f;
    }

    public DefenseCardController FindNearestDefenseInRow(GridController gridController, Vector3 enemyWorldPosition)
    {
        if (gridController == null) return null;

        DefenseCardController nearest = null;
        float minDistance = float.MaxValue;

        for (int col = 0; col < gridController.Columns; col++)
        {
            DefenseCardController defense = gridController.GetDefenseAt(rowIndex, col);

            if (defense != null && !defense.Model.IsDestroyed)
            {
                Vector3 defenseWorldPos = defense.View.RectTransform.position;
                float signedDistance = defenseWorldPos.x - enemyWorldPosition.x;

                if (signedDistance < 0)
                {
                    float absDistance = Mathf.Abs(signedDistance);

                    if (absDistance < minDistance)
                    {
                        minDistance = absDistance;
                        nearest = defense;
                    }
                }
            }
        }

        return nearest;
    }

    public void NotifyReachedBase()
    {
        OnReachedBase?.Invoke();
    }

    private void Die()
    {
        isAlive = false;
        isMoving = false;
        isAttacking = false;
        currentSpeed = 0f;
        OnDeath?.Invoke();
    }
}