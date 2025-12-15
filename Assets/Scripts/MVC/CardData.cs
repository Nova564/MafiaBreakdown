using UnityEngine;

public enum DefenseType
{
    Basic,
    Wall,
    Sniper,
    Area
}

[CreateAssetMenu(fileName = "NewCard", menuName = "Game/Card Data")]
public class CardData : ScriptableObject
{
    [Header("Visual")]
    public string cardName = "Defense Tower";
    public Color cardColor = Color.blue;
    public Color defenseColor = Color.cyan;
    public Sprite cardSprite;

    [Header("Stats")]
    public float maxHealth = 100f;
    public float attackDamage = 15f;
    
    [Header("Attack Range")]
    [Tooltip("portée d'attaque pourcentage d'écran")]
    [Range(0f, 100f)]
    public float attackRangePercent = 15f; 
    
    [Tooltip("valeur fixe en pixel (placeholder)")]
    public float attackRange = 150f; //placeholder
    
    public float attackSpeed = 1f; // attaques par seconde

    [Header("Elixir Cost")]
    public int elixirCost = 5;

    [Header("Type")]
    public DefenseType defenseType = DefenseType.Basic;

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