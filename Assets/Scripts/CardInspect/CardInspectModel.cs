using UnityEngine;

public class CardInspectModel
{
    private CardData currentCardData;
    private bool isInspecting;
    private float previousTimeScale;

    public CardData CurrentCardData => currentCardData;
    public bool IsInspecting => isInspecting;

    public event System.Action<CardData> OnCardInspected;
    public event System.Action OnInspectClosed;

    public void InspectCard(CardData cardData)
    {
        if (cardData == null) return;

        currentCardData = cardData;
        isInspecting = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        OnCardInspected?.Invoke(cardData);
    }

    public void CloseInspect()
    {
        if (!isInspecting) return;

        isInspecting = false;
        Time.timeScale = previousTimeScale;
        currentCardData = null;

        OnInspectClosed?.Invoke();
    }

    public string GetCardDescription()
    {
        if (currentCardData == null) return "";
        //description du description panel
        string description = $"<b>Type:</b> {currentCardData.defenseType}\n";
        description += $"<b>Coût:</b> {currentCardData.elixirCost} élixir\n\n";
        description += $"<b>Santé:</b> {currentCardData.maxHealth}\n";

        if (currentCardData.defenseType != DefenseType.Wall)
        {
            description += $"<b>Dégâts:</b> {currentCardData.attackDamage}\n";
            description += $"<b>Vitesse d'attaque:</b> {currentCardData.attackSpeed:F2}s\n";
            description += $"<b>Portée:</b> {currentCardData.attackRange}\n";
        }

        return description;
    }
}