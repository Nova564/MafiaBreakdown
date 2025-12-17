using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridController gridController;
    [SerializeField] private RectTransform enemyContainer;

    [Header("Enemy Types")]
    [SerializeField] private EnemyData[] enemyTypes;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 3f;

    private List<EnemyController> activeEnemies = new List<EnemyController>();
    private bool isSpawning = false;

    private void Start()
    {
        StartCoroutine(InitializeSpawner());
    }

    private IEnumerator InitializeSpawner()
    {
        while (gridController == null || !gridController.IsInitialized)
        {
            yield return null;
        }

        yield return new WaitForEndOfFrame();

        SetupEnemyContainer();
        StartSpawning();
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

    [ContextMenu("Start Spawning")]
    public void StartSpawning()
    {
        if (!isSpawning)
        {
            isSpawning = true;
            StartCoroutine(SpawnRoutine());
        }
    }

    [ContextMenu("Stop Spawning")]
    public void StopSpawning()
    {
        isSpawning = false;
        StopAllCoroutines();
    }

    private IEnumerator SpawnRoutine()
    {
        while (isSpawning)
        {
            SpawnRandomEnemy();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    [ContextMenu("Spawn Random Enemy")]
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

        GameObject enemyObj = new GameObject($"Enemy_{enemyData.enemyName}");
        enemyObj.transform.SetParent(enemyContainer);

        RectTransform enemyRect = enemyObj.AddComponent<RectTransform>();
        enemyRect.localScale = Vector3.one;

        Vector2 cellSize = gridController.View.CellSize;
        //Vector2 enemySize = cellSize * enemySizeMultiplier;
        Vector2 enemySize = new Vector2(
            cellSize.x * enemyData.widthMultiplier,
            cellSize.y * enemyData.heightMultiplier
        );
        enemyRect.sizeDelta = enemySize;

        EnemyView enemyView = enemyObj.AddComponent<EnemyView>();
        EnemyController enemyController = enemyObj.AddComponent<EnemyController>();

        Vector2 spawnPosition = GetSpawnPosition(row);
        enemyController.Initialize(enemyData, row, spawnPosition, gridController);

        activeEnemies.Add(enemyController);
    }

    private Vector2 GetSpawnPosition(int row)
    {
        GridCellView lastCell = gridController.View.GetCellView(row, gridController.Columns - 1);

        if (lastCell != null)
        {
            RectTransform lastCellRect = lastCell.RectTransform;
            Vector3 cellWorldPos = lastCellRect.position;
            Vector2 localPos = enemyContainer.InverseTransformPoint(cellWorldPos);

            float xPos = localPos.x + (gridController.View.CellSize.x / 2f) + gridController.View.Spacing.x;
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
}