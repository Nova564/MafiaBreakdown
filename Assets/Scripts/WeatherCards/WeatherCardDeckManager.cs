using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeatherCardDeckManager : MonoBehaviour
{
    [Header("Deck Configuration")]
    [SerializeField] private List<WeatherCardsData> availableWeatherCards;
    [SerializeField] private int handSize = 2;

    [Header("References")]
    [SerializeField] private WeatherDeckView weatherDeckView;
    [SerializeField] private EnemySpawner enemySpawner;

    private WeatherDeckModel weatherDeckModel;
    private Dictionary<EnemyController, List<Coroutine>> activeEffects = new Dictionary<EnemyController, List<Coroutine>>();

    private void Start()
    {
        Initialize();

        if (WeatherEffectVisualizer.Instance == null)
        {
            GameObject visualizerObj = new GameObject("WeatherEffectVisualizer"); //init pour weathereffectvisualizer
            visualizerObj.AddComponent<WeatherEffectVisualizer>();
        }
    }

    private void Initialize()
    {
        if (availableWeatherCards == null || availableWeatherCards.Count == 0)
        {
            return;
        }

        if (weatherDeckView == null)
        {
            return;
        }

        if (enemySpawner == null)
        {
            enemySpawner = FindFirstObjectByType<EnemySpawner>();
        }

        weatherDeckModel = new WeatherDeckModel(handSize, availableWeatherCards);
        weatherDeckView.Initialize(handSize);

        weatherDeckModel.OnWeatherCardAdded += OnWeatherCardAdded;
        weatherDeckModel.OnWeatherCardUsed += OnWeatherCardUsed;

        Debug.Log("[WeatherCardDeckManager] Initialisé avec succès");
    }

    public void OnEnemyKilled()
    {
        if (weatherDeckModel == null) return;

        if (weatherDeckModel.IsFull)
        {
            Debug.Log("[WeatherCardDeckManager] Slots pleins, pas de drop possible");
            return;
        }

        WeatherCardsData droppedCard = weatherDeckModel.RollForWeatherCard();

        if (droppedCard != null)
        {
            bool added = weatherDeckModel.TryAddWeatherCard(droppedCard);
            if (added)
            {
                Debug.Log($"[WeatherCardDeckManager] Weather Card droppée: {droppedCard.cardName}");
            }
        }
    }

    public void OnWeatherCardClicked(int slotIndex)
    {
        if (weatherDeckModel == null) return;

        if (enemySpawner == null)
        {
            Debug.LogWarning("[WeatherCardDeckManager] no enemy spawner");
            return;
        }

        List<EnemyController> enemies = enemySpawner.GetActiveEnemies();

        if (enemies == null || enemies.Count == 0)
        {
            Debug.Log("[WeatherCardDeckManager] no enemy can be aimed");
            return;
        }

        WeatherCardsData cardData = weatherDeckModel.GetWeatherCardAtSlot(slotIndex);
        if (cardData != null)
        {
            ApplyWeatherEffect(cardData, enemies);
            weatherDeckModel.UseWeatherCard(slotIndex);
        }
    }

    private void OnWeatherCardAdded(int slotIndex, WeatherCardsData cardData)
    {
        weatherDeckView.DisplayCard(slotIndex, cardData, this);
    }

    private void OnWeatherCardUsed(int slotIndex)
    {
        weatherDeckView.RemoveCard(slotIndex);
    }

    private void ApplyWeatherEffect(WeatherCardsData cardData, List<EnemyController> enemies)
    {

        switch (cardData.effectType)
        {
            case WeatherEffectType.Fire:
                ApplyFireEffect(cardData, enemies);
                break;
            case WeatherEffectType.Ice:
                ApplyIceEffect(cardData, enemies);
                break;
            case WeatherEffectType.Thorns:
                ApplyThornsEffect(cardData, enemies);
                break;
        }
    }

    private void ApplyFireEffect(WeatherCardsData cardData, List<EnemyController> enemies)
    {
        foreach (var enemy in enemies)
        {
            if (enemy != null && enemy.Model.IsAlive)
            {
                if (WeatherEffectVisualizer.Instance != null)
                {
                    WeatherEffectVisualizer.Instance.AttachEffectToEnemy(enemy, cardData, cardData.effectDuration);
                }

                Coroutine effect = StartCoroutine(FireDamageOverTime(enemy, cardData));
                TrackEffect(enemy, effect);
            }
        }
    }

    private IEnumerator FireDamageOverTime(EnemyController enemy, WeatherCardsData cardData)
    {
        float elapsed = 0f;
        float damageInterval = 0.5f;
        float nextDamageTime = 0f;

        while (elapsed < cardData.effectDuration && enemy != null && enemy.Model.IsAlive)
        {
            if (elapsed >= nextDamageTime)
            {
                enemy.TakeDamage(cardData.damagePerSecond * damageInterval);
                nextDamageTime += damageInterval;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        UntrackEffect(enemy);
    }

    private void ApplyIceEffect(WeatherCardsData cardData, List<EnemyController> enemies)
    {
        foreach (var enemy in enemies)
        {
            if (enemy != null && enemy.Model.IsAlive)
            {
                if (WeatherEffectVisualizer.Instance != null)
                {
                    WeatherEffectVisualizer.Instance.AttachEffectToEnemy(enemy, cardData, cardData.effectDuration);
                }

                Coroutine effect = StartCoroutine(IceSlowOverTime(enemy, cardData));
                TrackEffect(enemy, effect);
            }
        }
    }

    private IEnumerator IceSlowOverTime(EnemyController enemy, WeatherCardsData cardData)
    {
        if (enemy == null || enemy.Model == null)
        {
            UntrackEffect(enemy);
            yield break;
        }

        float originalSpeed = enemy.Model.CurrentSpeed;
        float slowedSpeed = originalSpeed * cardData.speedMultiplier;

        enemy.Model.SetSpeed(slowedSpeed);


        float elapsed = 0f;
        while (elapsed < cardData.effectDuration)
        {
            if (enemy == null || enemy.Model == null || !enemy.Model.IsAlive)
            {
                UntrackEffect(enemy);
                yield break;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (enemy != null && enemy.Model != null)
        {
            enemy.Model.SetSpeed(originalSpeed);
        }

        UntrackEffect(enemy);
    }

    private void ApplyThornsEffect(WeatherCardsData cardData, List<EnemyController> enemies)
    {
        foreach (var enemy in enemies)
        {
            if (enemy != null && enemy.Model.IsAlive)
            {
                if (WeatherEffectVisualizer.Instance != null)
                {
                    WeatherEffectVisualizer.Instance.AttachEffectToEnemy(enemy, cardData, cardData.stunDuration);
                }

                Coroutine effect = StartCoroutine(ThornStunOverTime(enemy, cardData));
                TrackEffect(enemy, effect);
            }
        }
    }

    private IEnumerator ThornStunOverTime(EnemyController enemy, WeatherCardsData cardData)
    {
        if (enemy == null || enemy.Model == null)
        {
            UntrackEffect(enemy);
            yield break;
        }

        float originalSpeed = enemy.Model.CurrentSpeed;
        bool wasMoving = enemy.Model.IsMoving;

        enemy.Model.SetSpeed(0f);
        enemy.Model.SetMoving(false);


        float elapsed = 0f;
        while (elapsed < cardData.stunDuration)
        {
            if (enemy == null || enemy.Model == null || !enemy.Model.IsAlive)
            {
                UntrackEffect(enemy);
                yield break;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (enemy != null && enemy.Model != null)
        {
            enemy.Model.SetSpeed(originalSpeed);
            enemy.Model.SetMoving(wasMoving);
        }

        UntrackEffect(enemy);
    }

    private void TrackEffect(EnemyController enemy, Coroutine effect)
    {
        if (enemy == null) return;

        if (!activeEffects.ContainsKey(enemy))
        {
            activeEffects[enemy] = new List<Coroutine>();
        }
        activeEffects[enemy].Add(effect);
    }

    private void UntrackEffect(EnemyController enemy)
    {
        if (enemy != null && activeEffects.ContainsKey(enemy))
        {
            activeEffects.Remove(enemy);
        }
    }

    public void OnEnemyDeath(EnemyController enemy)
    {
        if (WeatherEffectVisualizer.Instance != null)
        {
            WeatherEffectVisualizer.Instance.RemoveAllEffectsFromEnemy(enemy);
        }
        if (activeEffects.ContainsKey(enemy))
        {
            foreach (var effect in activeEffects[enemy])
            {
                if (effect != null)
                {
                    StopCoroutine(effect);
                }
            }
            activeEffects.Remove(enemy);
        }
    }

    private void OnDestroy()
    {
        if (weatherDeckModel != null)
        {
            weatherDeckModel.OnWeatherCardAdded -= OnWeatherCardAdded;
            weatherDeckModel.OnWeatherCardUsed -= OnWeatherCardUsed;
        }

        foreach (var effects in activeEffects.Values)
        {
            foreach (var effect in effects)
            {
                if (effect != null)
                {
                    StopCoroutine(effect);
                }
            }
        }
        activeEffects.Clear();
    }
}