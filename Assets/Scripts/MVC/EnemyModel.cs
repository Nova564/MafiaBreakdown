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

    private void Die()
    {
        isAlive = false;
        isMoving = false;
        isAttacking = false;
        currentSpeed = 0f;
        OnDeath?.Invoke();
    }
}