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
    public float moveSpeed = 50f;
    public float attackDamage = 10f;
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
}

public enum EnemyType
{
    //selon le type on pourra gérer dans le code si ils ont des gimmicks genre ignorer les defense etc
    Melee,      // corps à corps
    Ranged,     // distance
    Tank,       // beaucoup de hp et lent
    Fast        // rapide mais faible
}