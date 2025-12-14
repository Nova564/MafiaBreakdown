using UnityEngine;

[CreateAssetMenu(fileName = "NewCard", menuName = "Tower Defense/Card Data")]
public class CardData : ScriptableObject
{
    [Header("Card Info")]
    public string cardName = "nom place holder";

    [Header("Visual - Colors")]
    public Color cardColor = Color.blue; //couleur dans le deck
    public Color defenseColor = Color.cyan; //couleur une fois posé

    [Header("Stats")]
    public int cost = 1;
    public string description = "description place holder";

}