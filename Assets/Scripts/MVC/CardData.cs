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