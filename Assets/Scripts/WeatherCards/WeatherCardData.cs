using UnityEngine;

[CreateAssetMenu(fileName = "NewWeatherCard", menuName = "Tower Defense/Weather Card Data")]
public class WeatherCardsData : ScriptableObject
{
    [Header("Identity")]
    public string cardName = "Weather Card";
    public Sprite cardSprite;
    public Color cardColor = Color.white;

    [Header("Prefab")]
    [Tooltip("Prefab de la Weather Card (optionnel: utilise le prefab par défaut si null)")]
    public GameObject cardPrefab;

    [Header("Effect Type")]
    public WeatherEffectType effectType;

    [Header("Drop Settings")]
    [Tooltip("Pourcentage de chance de drop par ennemi tué (0-100)")]
    [Range(0f, 100f)]
    public float dropChancePercent = 15f;

    [Header("Effect Stats")]
    [Tooltip("Durée de l'effet en secondes")]
    public float effectDuration = 5f;

    [Tooltip("Dégâts par seconde (pour Fire)")]
    public float damagePerSecond = 5f;

    [Tooltip("Multiplicateur de vitesse (pour Ice, 0.5 = 50% de vitesse)")]
    [Range(0f, 1f)]
    public float speedMultiplier = 0.5f;

    [Tooltip("Durée du stun en secondes (pour Thorns)")]
    public float stunDuration = 3f;

    [Header("Visual Effects")]
    public GameObject effectPrefab;
    public Sprite effectSprite;

    [Header("Animation")]
    [Tooltip("Animation sprite sheet pour l'effet")]
    public Sprite[] animationSprites;
    public float animationSpeed = 10f;
}

public enum WeatherEffectType
{
    Fire,       // Dégâts continus
    Ice,        // Ralentissement
    Thorns      // Stun complet
}