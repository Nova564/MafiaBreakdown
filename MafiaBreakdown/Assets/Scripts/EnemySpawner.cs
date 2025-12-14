using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private RectTransform enemyContainer;
    [SerializeField] private GameObject enemyPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float enemySpeed = 100f;
    [SerializeField] private Vector2 enemySize = new Vector2(50f, 50f);

    private List<Enemy> activeEnemies = new List<Enemy>();
    private bool isSpawning = false;

    private void Start()
    {
        StartCoroutine(InitializeSpawner());
    }

    private IEnumerator InitializeSpawner()
    {
        while (gridManager == null || !gridManager.IsInitialized)
        {
            yield return null;
        }
        //attendre pour l'initialisation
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
            if (gridManager != null && gridManager.GridContainer != null)
            {
                enemyContainer.SetParent(gridManager.GridContainer.parent);
                enemyContainer.SetAsLastSibling();

                // s'alligner a la grid
                enemyContainer.anchorMin = gridManager.GridContainer.anchorMin;
                enemyContainer.anchorMax = gridManager.GridContainer.anchorMax;
                enemyContainer.pivot = gridManager.GridContainer.pivot;
                enemyContainer.anchoredPosition = gridManager.GridContainer.anchoredPosition;
            }
            else
            {
                enemyContainer.SetParent(transform);
            }
        }
    }

    [ContextMenu("Start Spawning")]//deb ug
    public void StartSpawning()
    {
        if (!isSpawning)
        {
            isSpawning = true;
            StartCoroutine(SpawnRoutine());
        }
    }

    [ContextMenu("Stop Spawning")] //debug
    public void StopSpawning()
    {
        isSpawning = false;
        StopAllCoroutines();
    }

    private IEnumerator SpawnRoutine()
    {
        while (isSpawning)
        {
            SpawnEnemyOnRandomRow();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    [ContextMenu("Spawn Enemy")]
    public void SpawnEnemyOnRandomRow()
    {
        if (gridManager == null)
        {
            Debug.LogError("pas de gridmanager");
            return;
        }

        if (!gridManager.IsInitialized)
        {
            Debug.LogError("gridmanager n'est pas initialisé");
            return;
        }

        int randomRow = Random.Range(0, gridManager.Rows);
        SpawnEnemy(randomRow);
    }

    public void SpawnEnemy(int row)
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("enemy prefab n'existe pas");
            return;
        }

        if (gridManager == null || !gridManager.IsInitialized)
        {
            Debug.LogError("le gridmanager a pas tout initialisé ou existe pas");
            return;
        }

        GameObject enemyObj = Instantiate(enemyPrefab, enemyContainer);
        Enemy enemy = enemyObj.GetComponent<Enemy>();

        if (enemy == null)
        {
            Debug.LogError("le prefab de l'enemey n'a pas le script enemy");
            Destroy(enemyObj);
            return;
        }

        Vector2 spawnPosition = GetSpawnPosition(row);

        enemy.Initialize(row, spawnPosition, enemySpeed);

        RectTransform enemyRect = enemyObj.GetComponent<RectTransform>();
        enemyRect.sizeDelta = enemySize;

        activeEnemies.Add(enemy);
    }

    private Vector2 GetSpawnPosition(int row)
    {
        GridCell lastCell = gridManager.GetCell(row, gridManager.Columns - 1);

        if (lastCell != null)
        {
            RectTransform lastCellRect = lastCell.GetComponent<RectTransform>();
            Vector3 cellWorldPos = lastCellRect.position;
            Vector2 localPos = enemyContainer.InverseTransformPoint(cellWorldPos);
            float xPos = localPos.x + (gridManager.CellSize.x / 2f) + gridManager.Spacing.x;
            float yPos = localPos.y; 

            Debug.Log($"spawn enemy a {row} a la pos :  ({xPos}, {yPos}) position world {cellWorldPos} et local :  {localPos}");

            return new Vector2(xPos, yPos);
        }
        return Vector2.zero;
    }

    private void Update()
    {
        CheckEnemiesReachedBase();
    }

    private void CheckEnemiesReachedBase()
    {
        if (gridManager == null || !gridManager.IsInitialized) return;

        for (int i = activeEnemies.Count - 1; i >= 0; i--)
        {
            if (activeEnemies[i] == null) continue;

            RectTransform enemyRect = activeEnemies[i].GetComponent<RectTransform>();

            //récup premiere cellule pour désigner la base
            GridCell firstCell = gridManager.GetCell(activeEnemies[i].RowIndex, 0);

            if (firstCell != null)
            {
                RectTransform firstCellRect = firstCell.GetComponent<RectTransform>();
                Vector3 cellWorldPos = firstCellRect.position;
                Vector2 localPos = enemyContainer.InverseTransformPoint(cellWorldPos);

                float basePosition = localPos.x - gridManager.CellSize.x;
                if (enemyRect.anchoredPosition.x < basePosition)
                {
                    activeEnemies[i].OnReachedBase();
                    activeEnemies.RemoveAt(i);
                }
            }
        }
    }

    public void OnEnemyDestroyed(Enemy enemy)
    {
        activeEnemies.Remove(enemy);
    }

    public List<Enemy> GetActiveEnemies()
    {
        return activeEnemies;
    }
}