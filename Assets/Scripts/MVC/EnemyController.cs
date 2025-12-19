using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private EnemyModel model;
    private EnemyView view;
    private GridController gridController;
    private Canvas canvas;
    private float cachedAttackRange;

    private float attackTimer;
    private bool isInitialized;

    public EnemyModel Model => model;
    public EnemyView View => view;

    private void Awake()
    {
        view = GetComponentInChildren<EnemyView>(true);

        if (view == null)
        {
            Debug.LogError("[EnemyController] EnemyView introuvable dans le prefab");
            enabled = false;
            return;
        }

        canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
            canvas = FindFirstObjectByType<Canvas>();
    }

    public void Initialize(EnemyData enemyData, int row, Vector2 startPosition, GridController grid)
    {
        model = new EnemyModel(enemyData, row);
        gridController = grid;

        cachedAttackRange = enemyData.GetAttackRange(canvas);

        Vector2 calculatedSize = CalculateEnemySize(enemyData);
        view.Initialize(enemyData, calculatedSize);
        view.SetPosition(startPosition);

        model.OnHealthChanged += OnHealthChanged;
        model.OnDeath += OnDeath;
        model.OnMovementChanged += OnMovementChanged;
        model.OnAttackStateChanged += OnAttackStateChanged;
        model.OnReachedBase += OnReachedBase;

        attackTimer = 0f;
        isInitialized = true;
    }

    private Vector2 CalculateEnemySize(EnemyData enemyData)
    {
        if (gridController != null)
        {
            Vector2 cellSize = gridController.Model.CellSize;
            return new Vector2(
                cellSize.x * enemyData.widthMultiplier,
                cellSize.y * enemyData.heightMultiplier
            );
        }
        return Vector2.one * 50f;
    }

    private void Update()
    {
        if (!isInitialized || !model.IsAlive) return;

        cachedAttackRange = model.EnemyData.GetAttackRange(canvas);

        CheckForDefenses();

        if (model.IsMoving)
        {
            Move();
            CheckReachedBase();
        }

        if (model.IsAttacking && model.TargetDefense != null)
        {
            Attack();
        }
    }

    private void Move()
    {
        Vector2 currentPos = view.GetPosition();
        currentPos.x -= model.CurrentSpeed * Time.deltaTime;
        view.SetPosition(currentPos);
    }

    private void CheckForDefenses()
    {
        Vector3 enemyWorldPos = view.RectTransform.position;
        DefenseCardController nearestDefense = model.FindNearestDefenseInRow(gridController, enemyWorldPos);

        if (nearestDefense != null)
        {
            Vector3 defenseWorldPos = nearestDefense.View.RectTransform.position;
            float horizontalDistance = Mathf.Abs(enemyWorldPos.x - defenseWorldPos.x);
            float signedDistance = defenseWorldPos.x - enemyWorldPos.x;

            float safetyMargin = model.CalculateSafetyMargin(Time.deltaTime);

            if (model.ShouldAttackTarget(horizontalDistance, signedDistance, cachedAttackRange, safetyMargin))
            {
                if (!model.IsAttacking || model.TargetDefense != nearestDefense)
                {
                    model.SetMoving(false);
                    model.SetAttacking(true);
                    model.SetTarget(nearestDefense);
                }
            }
            else if (model.IsAttacking && model.TargetDefense == nearestDefense)
            {
                if (model.ShouldStopAttacking(signedDistance, horizontalDistance, cachedAttackRange))
                {
                    model.SetMoving(true);
                    model.SetAttacking(false);
                    model.SetTarget(null);
                }
            }
        }
        else
        {
            if (model.IsAttacking || !model.IsMoving)
            {
                model.SetMoving(true);
                model.SetAttacking(false);
                model.SetTarget(null);
            }
        }
    }

    private void Attack()
    {
        if (model.TargetDefense == null) return;
        if (model.TargetDefense.Model.IsDestroyed)
        {
            model.SetTarget(null);
            model.SetAttacking(false);
            model.SetMoving(true);
            return;
        }

        attackTimer += Time.deltaTime;
        float attackInterval = 1f / model.EnemyData.attackSpeed;

        if (attackTimer >= attackInterval)
        {
            attackTimer = 0f;
            model.TargetDefense.TakeDamage(model.EnemyData.attackDamage);

            if (model.TargetDefense.Model.IsDestroyed)
            {
                model.SetTarget(null);
                model.SetAttacking(false);
                model.SetMoving(true);
            }
        }
    }

    private void CheckReachedBase()
    {
        GridCellView firstCell = gridController.View.GetCellView(model.RowIndex, 0);
        if (firstCell != null)
        {
            float basePosition = firstCell.RectTransform.anchoredPosition.x;

            if (view.GetPosition().x < basePosition)
            {
                model.NotifyReachedBase();
            }
        }
    }

    private void OnReachedBase()
    {
        Debug.Log($"[EnemyController] {model.EnemyData.enemyName} a atteint la base");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.Defeat();
        }

        Destroy(gameObject);
    }

    public void TakeDamage(float damage)
    {
        model.TakeDamage(damage);
        view.PlayHitFeedback();
    }

    private void OnHealthChanged(float newHealth)
    {
        view.UpdateHealthBar(model.HealthPercent, model.GetHealthBarColor());
    }

    private void OnDeath()
    {
        WeatherCardDeckManager weatherManager = FindFirstObjectByType<WeatherCardDeckManager>();
        if (weatherManager != null)
        {
            weatherManager.OnEnemyKilled();
            weatherManager.OnEnemyDeath(this);
        }

        view.PlayDeathAnimation();
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        view.AnimateFadeOut(0.5f);
        yield return new WaitForSeconds(0.5f);

        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        if (spawner != null)
        {
            spawner.OnEnemyDestroyed(this);
        }

        Destroy(gameObject);
    }

    private void OnMovementChanged(bool isMoving)
    {
        view.SetWalking(isMoving);
    }

    private void OnAttackStateChanged(bool isAttacking)
    {
        if (isAttacking)
            view.PlayAttackAnimation();
    }



    private void OnDestroy()
    {
        if (model != null)
        {
            model.OnHealthChanged -= OnHealthChanged;
            model.OnDeath -= OnDeath;
            model.OnMovementChanged -= OnMovementChanged;
            model.OnAttackStateChanged -= OnAttackStateChanged;
            model.OnReachedBase -= OnReachedBase;
        }
    }
}