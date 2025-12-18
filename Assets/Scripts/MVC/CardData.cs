using UnityEngine;

public enum DefenseType
{
    Basic,
    Wall,
    Sniper,
    Area
}

[CreateAssetMenu(fileName = "NewCard", menuName = "Tower Defense/Card Data")]
public class CardData : ScriptableObject
{
    [Header("Visual")]
    public Sprite cardSprite;
    public Color cardColor = Color.white;
    public Color defenseColor = Color.blue;

    [Header("Defense Sprite")]
    [Tooltip("Sprite de la défense une fois posée sur la grille")]
    public Sprite defenseSprite;

    [Tooltip("Prefab de la défense (utilisé à la place du sprite si défini)")]
    public GameObject defensePrefab;

    [Tooltip("Prefab d'effet de summon (optionnel)")]
    public GameObject summonEffectPrefab;

    [Header("Animation")]
    [Tooltip("AnimatorController pour les animations du sprite")]
    public RuntimeAnimatorController animatorController;

    [Header("Projectile (pour attaques à distance)")]
    [Tooltip("Sprite du projectile (null = pas de projectile, dégâts instantanés)")]
    public Sprite projectileSprite;

    [Header("Prefab")]
    public GameObject cardPrefab;

    [Header("Basic Info")]
    public string cardName;
    [TextArea(3, 6)]
    public string description;
    public DefenseType defenseType;
    public int elixirCost;

    [Header("Stats")]
    public float maxHealth;
    public float attackDamage;
    public float attackSpeed;
    public float attackRange;
}