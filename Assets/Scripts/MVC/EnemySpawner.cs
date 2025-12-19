using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridController gridController;
    [SerializeField] private RectTransform enemyContainer;
    [SerializeField] private TextMeshProUGUI waveCounterText;
    [SerializeField] private CanvasShakeController canvasShakeController;

    [Header("Enemy Types")]
    [SerializeField] private EnemyData[] enemyTypes;

    [Header("Wave Settings")]
    [SerializeField] private int firstWaveSpawn = 10;
    [SerializeField] private int numberOfWaves = 10;
    [SerializeField] private float difficultyMultiplier = 1.2f;
    [SerializeField] private int enemyAdditionPerWave = 5;
    [SerializeField] private float spawnIntervalReduction = 0.5f;
    [SerializeField] private float baseSpawnInterval = 3f;
    [SerializeField] private float minSpawnInterval = 0.5f;

    [Header("Camera Shake Settings")]
    [SerializeField] private float waveCompletionShakeDuration = 0.5f;
    [SerializeField] private float waveCompletionShakeStrength = 30f;

    [SerializeField] private EnemyController enemyPrefab;

    private List<EnemyController> activeEnemies = new List<EnemyController>();
    private bool isSpawning = false;
    private int currentWave = 0;
    private int enemiesSpawnedThisWave = 0;
    private int enemiesToSpawnThisWave = 0;
    private float currentSpawnInterval;
    private float currentDifficultyMultiplier = 1f;

    private Dictionary<EnemyData, EnemyDataCache> baseEnemyDataCache = new Dictionary<EnemyData, EnemyDataCache>();

    private void Start()
    {
        CacheBaseEnemyData();
        StartCoroutine(InitializeSpawner());
    }

    private void CacheBaseEnemyData()
    {
        baseEnemyDataCache.Clear();

        if (enemyTypes != null)
        {
            foreach (EnemyData enemyData in enemyTypes)
            {
                if (enemyData != null)
                {
                    baseEnemyDataCache[enemyData] = new EnemyDataCache
                    {
                        maxHealth = enemyData.maxHealth,
                        moveSpeed = enemyData.moveSpeed,
                        attackDamage = enemyData.attackDamage
                    };
                }
            }
        }
    }

    private void ResetEnemyData()
    {
        if (enemyTypes != null)
        {
            foreach (EnemyData enemyData in enemyTypes)
            {
                if (enemyData != null && baseEnemyDataCache.ContainsKey(enemyData))
                {
                    EnemyDataCache cache = baseEnemyDataCache[enemyData];
                    enemyData.maxHealth = cache.maxHealth;
                    enemyData.moveSpeed = cache.moveSpeed;
                    enemyData.attackDamage = cache.attackDamage;
                }
            }
        }
    }

    private IEnumerator InitializeSpawner()
    {
        while (gridController == null || !gridController.IsInitialized)
        {
            yield return null;
        }

        yield return new WaitForEndOfFrame();

        SetupEnemyContainer();
        currentSpawnInterval = baseSpawnInterval;
        StartWaveSystem();
    }

    private void SetupEnemyContainer()
    {
        if (enemyContainer == null)
        {
            GameObject container = new GameObject("EnemyContainer");
            enemyContainer = container.AddComponent<RectTransform>();

            if (gridController != null && gridController.View.GridContainer != null)
            {
                RectTransform gridContainer = gridController.View.GridContainer;

                enemyContainer.SetParent(gridContainer.parent);
                enemyContainer.SetAsLastSibling();
                enemyContainer.anchorMin = gridContainer.anchorMin;
                enemyContainer.anchorMax = gridContainer.anchorMax;
                enemyContainer.pivot = gridContainer.pivot;
                enemyContainer.anchoredPosition = gridContainer.anchoredPosition;
            }
        }
    }

    [ContextMenu("Start Wave System")]
    public void StartWaveSystem()
    {
        if (!isSpawning)
        {
            ResetWaveSystem();
            isSpawning = true;
            StartCoroutine(WaveSystemRoutine());
        }
    }

    [ContextMenu("Stop Wave System")]
    public void StopWaveSystem()
    {
        isSpawning = false;
        StopAllCoroutines();
        ResetWaveSystem();
    }

    private void ResetWaveSystem()
    {
        currentWave = 0;
        enemiesSpawnedThisWave = 0;
        enemiesToSpawnThisWave = 0;
        currentSpawnInterval = baseSpawnInterval;
        currentDifficultyMultiplier = 1f;
        ResetEnemyData();
    }

    private IEnumerator WaveSystemRoutine()
    {
        while (isSpawning && currentWave < numberOfWaves)
        {
            currentWave++;
            StartNewWave();
            yield return StartCoroutine(SpawnWave());
            yield return StartCoroutine(WaitForWaveCompletion());

            // délai entre les vagues
            yield return new WaitForSeconds(2f);
        }

        if (currentWave >= numberOfWaves)
        {
            OnAllWavesCompleted();
        }
    }

    private void StartNewWave()
    {
        currentDifficultyMultiplier = Mathf.Pow(difficultyMultiplier, currentWave - 1);

        int additionalEnemies = Mathf.RoundToInt((currentWave - 1) * enemyAdditionPerWave * currentDifficultyMultiplier);
        enemiesToSpawnThisWave = firstWaveSpawn + additionalEnemies;

        currentSpawnInterval = Mathf.Max(
            minSpawnInterval,
            baseSpawnInterval - ((currentWave - 1) * spawnIntervalReduction)
        );

        enemiesSpawnedThisWave = 0;

        UpdateWaveCounter();
    }

    private IEnumerator SpawnWave()
    {
        while (enemiesSpawnedThisWave < enemiesToSpawnThisWave)
        {
            SpawnRandomEnemy();
            enemiesSpawnedThisWave++;
            yield return new WaitForSeconds(currentSpawnInterval);
        }
    }

    private IEnumerator WaitForWaveCompletion()
    {
        while (activeEnemies.Count > 0)
        {
            yield return new WaitForSeconds(0.5f);
        }

        TriggerWaveCompletionShake();

        NotificationManager.Instance.Show($"Bravo! La vague {currentWave} est terminé", 2f);

        if (currentWave < numberOfWaves)
            NotificationManager.Instance.Show("Fais attention à la prochaine vague", 2f);

        Debug.Log($"[EnemySpawner] Vague {currentWave} terminée");
    }

    private void TriggerWaveCompletionShake()
    {
        if (canvasShakeController != null)
        {
            canvasShakeController.TriggerShake(waveCompletionShakeDuration, waveCompletionShakeStrength);
        }
        else
        {
            Debug.LogWarning("[EnemySpawner] CanvasShakeController pas assigné");
        }
    }

    private void UpdateWaveCounter()
    {
        if (waveCounterText != null)
        {
            waveCounterText.text = $"VAGUE {currentWave}/{numberOfWaves}";
        }
    }

    public void SpawnRandomEnemy()
    {
        if (enemyTypes == null || enemyTypes.Length == 0)
        {
            Debug.LogError("[EnemySpawner] pas de types d'ennemis assigné (enemydata dans l'inspector)");
            return;
        }

        int randomRow = Random.Range(0, gridController.Rows);
        EnemyData randomEnemyData = enemyTypes[Random.Range(0, enemyTypes.Length)];

        SpawnEnemy(randomEnemyData, randomRow);
    }

    public void SpawnEnemy(EnemyData enemyData, int row)
    {
        if (enemyData == null)
        {
            Debug.LogError("[EnemySpawner] enemy data est null");
            return;
        }

        if (gridController == null || !gridController.IsInitialized)
        {
            Debug.LogError("[EnemySpawner] grid controller pas encore init");
            return;
        }

        EnemyController enemyController = Instantiate(enemyPrefab, enemyContainer);
        EnemyView enemyView = enemyContainer.GetComponent<EnemyView>();
        RectTransform enemyRect = enemyController.GetComponent<RectTransform>();

        enemyRect.localScale = Vector3.one;

        Vector2 cellSize = gridController.Model.CellSize;
        Vector2 enemySize = new Vector2(
            cellSize.x * enemyData.widthMultiplier,
            cellSize.y * enemyData.heightMultiplier
        );
        enemyRect.sizeDelta = enemySize;

        Vector2 spawnPosition = GetSpawnPosition(row);
        enemyController.Initialize(enemyData, row, spawnPosition, gridController);

        ApplyDifficultyMultiplier(enemyController);

        activeEnemies.Add(enemyController);
    }

    private void ApplyDifficultyMultiplier(EnemyController enemy)
    {
        if (currentDifficultyMultiplier <= 1f) return;

        EnemyModel model = enemy.Model;

        float healthBoost = model.MaxHealth * (currentDifficultyMultiplier - 1f);
        model.Heal(healthBoost);

        model.MultiplySpeed(currentDifficultyMultiplier);

        float boostedAttack = model.EnemyData.attackDamage * currentDifficultyMultiplier;

    }

    private Vector2 GetSpawnPosition(int row)
    {
        GridCellView lastCell = gridController.View.GetCellView(row, gridController.Columns - 1);

        if (lastCell != null)
        {
            RectTransform lastCellRect = lastCell.RectTransform;
            Vector3 cellWorldPos = lastCellRect.position;
            Vector2 localPos = enemyContainer.InverseTransformPoint(cellWorldPos);

            float xPos = localPos.x + (gridController.Model.CellSize.x / 2f) + gridController.Model.Spacing.x;
            float yPos = localPos.y;

            return new Vector2(xPos, yPos);
        }

        return Vector2.zero;
    }

    public void OnEnemyDestroyed(EnemyController enemy)
    {
        activeEnemies.Remove(enemy);
    }

    public List<EnemyController> GetActiveEnemies()
    {
        return activeEnemies;
    }

    private void OnAllWavesCompleted()
    {
        GameManager.Instance.Win();
        ResetWaveSystem();
    }

    private void OnDestroy()
    {
        ResetEnemyData();
    }

    public int CurrentWave => currentWave;
    public int TotalWaves => numberOfWaves;
    public int ActiveEnemyCount => activeEnemies.Count;

    private class EnemyDataCache // valeur qui vont changer, les stocker pour le reset après une session de jeu
    {
        public float maxHealth;
        public float moveSpeed;
        public float attackDamage;
    }
}