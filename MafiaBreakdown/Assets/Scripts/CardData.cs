using UnityEngine;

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
    public float attackRange = 150f; // c'est en unité pixels
    public float attackSpeed = 1f; // attaques par seconde
    public int elexirCost = 5; //gérer son cout en elexir

    [Header("Type")]
    public DefenseType defenseType = DefenseType.Basic;
}

public enum DefenseType
{
    //ajouter ici au besoin d'autres types de defenses comme explosives etc
    Basic,      //basique attaque au corps à corps
    LongRange,     //attaque à distance ? 
    Wall        // mur sans attaque
}