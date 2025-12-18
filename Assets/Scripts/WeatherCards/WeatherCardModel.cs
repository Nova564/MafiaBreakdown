using System;
using UnityEngine;

public class WeatherCardModel
{
    private WeatherCardsData cardData;
    private int slotIndex;
    private bool isHovering;

    public WeatherCardsData CardData => cardData;
    public int SlotIndex => slotIndex;
    public bool IsHovering => isHovering;

    public event Action<bool> OnHoveringStateChanged;

    public WeatherCardModel(WeatherCardsData data, int slot)
    {
        cardData = data;
        slotIndex = slot;
        isHovering = false;
    }

    public void SetHovering(bool hovering)
    {
        if (isHovering != hovering)
        {
            isHovering = hovering;
            OnHoveringStateChanged?.Invoke(isHovering);
        }
    }
}