using System.Collections;
//using UnityEditor.Build.Content;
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
            Debug.LogError("[EnemyController] EnemyView introuvable dans le prefab (root/enfant)");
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

        view.Initialize(enemyData, gridController, 0.9f);
        view.SetPosition(startPosition);
        model.OnHealthChanged += OnHealthChanged;
        model.OnDeath += OnDeath;
        model.OnMovementChanged += OnMovementChanged;
        model.OnAttackStateChanged += OnAttackStateChanged;
        model.OnTargetChanged += OnTargetChanged;
        model.OnSpeedChanged += OnSpeedChanged; 

        attackTimer = 0f;
        isInitialized = true;
    }

    private void Update()
    {
        if (!isInitialized || !model.IsAlive) return;

        cachedAttackRange = model.EnemyData.GetAttackRange(canvas);

        CheckForDefenses();

        if (model.IsMoving)
        {
            Move();
            OnMovementChanged(true);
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
        DefenseCardController nearestDefense = FindNearestDefenseInRow();

        if (nearestDefense != null)
        {
            // positions dans le meme espace sinon bug complet
            Vector3 enemyWorldPos = view.RectTransform.position;
            Vector3 defenseWorldPos = nearestDefense.View.RectTransform.position;
            float horizontalDistance = Mathf.Abs(enemyWorldPos.x - defenseWorldPos.x);
            float signedDistance = defenseWorldPos.x - enemyWorldPos.x;

            // s'arreter un peu avant 
            float safetyMargin = model.CurrentSpeed * Time.deltaTime * 3f;
            float effectiveRange = cachedAttackRange + safetyMargin;


            if (signedDistance < 0 && horizontalDistance <= effectiveRange)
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
                // si dépasse la cible ou trop loin avancer
                if (signedDistance >= 0 || horizontalDistance > cachedAttackRange * 1.5f)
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

    private DefenseCardController FindNearestDefenseInRow()
    {
        if (gridController == null)
        {
            return null;
        }

        DefenseCardController nearest = null;
        float minDistance = float.MaxValue;

        Vector3 enemyWorldPos = view.RectTransform.position;

        for (int col = 0; col < gridController.Columns; col++)
        {
            DefenseCardController defense = gridController.GetDefenseAt(model.RowIndex, col);

            if (defense != null && !defense.Model.IsDestroyed)
            {
                Vector3 defenseWorldPos = defense.View.RectTransform.position;
                float signedDistance = defenseWorldPos.x - enemyWorldPos.x;

                if (signedDistance < 0)
                {
                    float absDistance = Mathf.Abs(signedDistance);

                    if (absDistance < minDistance)
                    {
                        minDistance = absDistance;
                        nearest = defense;
                    }
                }
            }
        }

        return nearest;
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
            OnAttackStateChanged(true);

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
            float basePosition = firstCell.RectTransform.anchoredPosition.x - gridController.View.CellSize.x;

            if (view.GetPosition().x < basePosition)
            {
                OnReachedBase();
            }
        }
    }

    private void OnReachedBase()
    {
        //gérer quand l'ennemi touche la base peut etre animation + gerer gameover
        Debug.Log($"[EnemyController] {model.EnemyData.enemyName} a touché la base c'est lose");

        GameManager.Instance.Defeat();

        Destroy(gameObject);
    }

    public void TakeDamage(float damage)
    {
        model.TakeDamage(damage);
        view.PlayHitFeedback();
    }

    private void OnHealthChanged(float newHealth)
    {
        view.SetHealthPercent(model.HealthPercent);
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
        view.FadeOut(0.5f);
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
        if (isMoving)
            view.SetWalking(true);
        else
            view.SetWalking(false);
    }

    private void OnAttackStateChanged(bool isAttacking)
    {
        if (isAttacking)
            view.PlayAttackAnimation();
    }

    private void OnTargetChanged(DefenseCardController target)
    {
        //ici quand la cible change
    }

    private void OnSpeedChanged(float newSpeed)
    {
        // eventuellement ajuster la vitesse de l'animation de marche
        // view.SetAnimationSpeed(newSpeed / model.EnemyData.moveSpeed);
        Debug.Log($"[EnemyController] {model.EnemyData.enemyName} vitesse changée: {newSpeed:F2}");
    }

    private void OnDestroy()
    {
        if (model != null)
        {
            model.OnHealthChanged -= OnHealthChanged;
            model.OnDeath -= OnDeath;
            model.OnMovementChanged -= OnMovementChanged;
            model.OnAttackStateChanged -= OnAttackStateChanged;
            model.OnTargetChanged -= OnTargetChanged;
            model.OnSpeedChanged -= OnSpeedChanged;
        }
    }
}