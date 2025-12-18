using System;
using System.Collections.Generic;
using UnityEngine;

public class WeatherDeckModel
{
    private List<WeatherCardsData> availableWeatherCards;
    private WeatherCardsData[] hand;
    private int handSize;

    public int HandSize => handSize;
    public int CurrentSlotCount { get; private set; }
    public bool IsFull => CurrentSlotCount >= handSize;

    public event Action<int, WeatherCardsData> OnWeatherCardAdded;
    public event Action<int> OnWeatherCardUsed;

    public WeatherDeckModel(int handSize, List<WeatherCardsData> availableCards)
    {
        this.handSize = handSize;
        this.availableWeatherCards = availableCards;
        this.hand = new WeatherCardsData[handSize];
        this.CurrentSlotCount = 0;
    }

    public bool TryAddWeatherCard(WeatherCardsData cardData)
    {
        if (IsFull || cardData == null)
        {
            Debug.Log($"[WeatherDeckModel] Impossible d'ajouter carte par slots manquant Slots: {CurrentSlotCount}/{handSize}");
            return false;
        }

        for (int i = 0; i < handSize; i++)
        {
            if (hand[i] == null)
            {
                hand[i] = cardData;
                CurrentSlotCount++;
                OnWeatherCardAdded?.Invoke(i, cardData);
                return true;
            }
        }

        return false;
    }

    public void UseWeatherCard(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < handSize && hand[slotIndex] != null)
        {
            hand[slotIndex] = null;
            CurrentSlotCount--;
            OnWeatherCardUsed?.Invoke(slotIndex);
        }
    }

    public WeatherCardsData GetWeatherCardAtSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < handSize)
            return hand[slotIndex];
        return null;
    }

    public WeatherCardsData RollForWeatherCard()
    {
        if (availableWeatherCards == null || availableWeatherCards.Count == 0)
            return null;

        WeatherCardsData selectedCard = availableWeatherCards[UnityEngine.Random.Range(0, availableWeatherCards.Count)];
        float roll = UnityEngine.Random.Range(0f, 100f);

        if (roll <= selectedCard.dropChancePercent)
        {
            return selectedCard;
        }

        return null;
    }
}