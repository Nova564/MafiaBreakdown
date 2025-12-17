using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Game/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Identity")]
    public string enemyName = "Basic Enemy";
    public Sprite enemySprite;
    public Color enemyColor = Color.red;

    [Header("Stats")]
    public float maxHealth = 100f;
    public float moveSpeed = 30f;
    public float attackDamage = 10f;

    [Header("Visual")]
    [Range(0.1f, 2f)] public float widthMultiplier = 0.5f;
    [Range(0.1f, 1f)] public float heightMultiplier = 1f;

    [Header("Attack Range")]
    [Tooltip("portée d'attaque en pourcentage d'ecran ")]
    [Range(0f, 100f)]
    public float attackRangePercent = 10f;

    [Tooltip("portée attack pixel fixe (placeholder)")]
    public float attackRange = 100f; // pixels
    public float attackSpeed = 1f; // attaque par seconde

    [Header("Behavior")]
    public EnemyType enemyType = EnemyType.Melee;
    public bool canAttackDefenses = true;
    public bool stopsAtDefenses = true;

    [Header("Animation (optionnel pour l'instant)")]
    public Sprite idleSprite;
    public Sprite walkSprite;
    public Sprite attackSprite;
    public Sprite deathSprite;

    public float GetAttackRange(Canvas canvas)
    {
        if (canvas != null && attackRangePercent > 0)
        {
            RectTransform canvasRect = canvas.GetComponent<RectTransform>();
            return canvasRect.rect.width * (attackRangePercent / 100f);
        }
        return attackRange;
    }
}

public enum EnemyType
{
    //selon le type on pourra gérer dans le code si ils ont des gimmicks genre ignorer les defense etc
    Melee,      // corps à corps
    Ranged,     // distance
    Tank,       // beaucoup de hp et lent
    Fast        // rapide mais faible
}