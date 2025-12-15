using UnityEngine;
using UnityEngine.EventSystems;

public class DefenseCardController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private DefenseCardModel model;
    private DefenseCardView view;
    private Canvas canvas;
    private CardDeckController deckController;
    private GridController gridController;
    private float attackTimer;

    [Header("Drag Settings")]
    [SerializeField][Range(0.5f, 1.5f)] private float dragSizeMultiplier = 0.8f; //taille pdt le drag

    public DefenseCardModel Model => model;
    public DefenseCardView View => view;

    private void Awake()
    {
        view = GetComponent<DefenseCardView>();
        canvas = GetComponentInParent<Canvas>();

        if (canvas == null)
            canvas = FindFirstObjectByType<Canvas>();
    }

    public void Initialize(CardData cardData, int slotIndex, CardDeckController deckController)
    {
        model = new DefenseCardModel(cardData, slotIndex);
        this.deckController = deckController;

        view.Initialize(cardData);

        // listeners
        model.OnPlacedStateChanged += OnPlacedStateChanged;
        model.OnDraggingStateChanged += OnDraggingStateChanged;
        model.OnHealthChanged += OnHealthChanged;
        model.OnDestroyed += OnDestroyed;

        attackTimer = 0f;
    }

    private void Update()
    {
        if (!model.IsPlaced || model.IsDestroyed) return;

        // attaque les ennemis a portée je voulais faire un test pour si c'était un mur avoir une reaction différente je sais pas quoi encore
        if (model.CardData.defenseType != DefenseType.Wall)
        {
            AttackEnemiesInRange();
        }
    }

    private void AttackEnemiesInRange()
    {
        attackTimer += Time.deltaTime;
        float attackInterval = 1f / model.CardData.attackSpeed;

        if (attackTimer >= attackInterval)
        {
            attackTimer = 0f;

            // ennemi le + proche
            EnemyController nearestEnemy = FindNearestEnemyInRange();

            if (nearestEnemy != null)
            {
                nearestEnemy.TakeDamage(model.CardData.attackDamage);
            }
        }
    }

    private EnemyController FindNearestEnemyInRange()
    {
        if (gridController == null)
        {
            Debug.LogWarning($"[DefenseCardController] le gridcontroller est nulle a la ligne : ({model.Row} et colonne : {model.Column})");
            return null;
        }

        // récup tout les ennemis actif on pourrait faire nso effets de weathert ici
        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        if (spawner == null)
        {
            return null;
        }

        var enemies = spawner.GetActiveEnemies();
        EnemyController nearest = null;
        float minDistance = float.MaxValue;
        Vector3 defenseWorldPos = view.RectTransform.position;

        foreach (var enemy in enemies)
        {
            if (enemy == null || !enemy.Model.IsAlive) continue;
            if (enemy.Model.RowIndex != model.Row)
            {
                continue;
            }
            Vector3 enemyWorldPos = enemy.View.RectTransform.position;
            float distance = Mathf.Abs(defenseWorldPos.x - enemyWorldPos.x);

            if (distance <= model.CardData.attackRange && distance < minDistance)
            {
                minDistance = distance;
                nearest = enemy;
            }
        }

        return nearest;
    }

    public void TakeDamage(float damage)
    {
        model.TakeDamage(damage);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (model.IsPlaced || canvas == null) return;

        model.SetDragging(true);

        view.SetColor(model.CardData.defenseColor);
        view.SetRaycastTarget(false);
        view.SetParent(canvas.transform, true);

        // Calculer la taille de drag en fonction de la taille originale (responsive)
        Vector2 dragSize = view.OriginalSize * dragSizeMultiplier;
        view.SetSize(dragSize);

        view.SetAlpha(0.6f);
        view.SetBlocksRaycasts(false);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint
        );
        view.SetPosition(localPoint);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (model.IsPlaced || canvas == null) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint
        );
        view.SetPosition(localPoint);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (model.IsPlaced) return;

        model.SetDragging(false);

        view.SetAlpha(1f);
        view.SetBlocksRaycasts(true);

        StartCoroutine(CheckPlacementAfterDrop());
    }

    private System.Collections.IEnumerator CheckPlacementAfterDrop()
    {
        yield return null;

        if (!model.IsPlaced)
        {
            Debug.Log($"[DefenseCardController] pas pu être posé retourne à la main");
            view.SetColor(model.CardData.cardColor);
            view.SetRaycastTarget(true);
            view.ReturnToHand();
        }
    }

    public void PlaceOnCell(RectTransform cellTransform, Vector2 cellSize, int row, int column, GridController grid)
    {
        gridController = grid;
        model.SetPlaced(true, row, column);
        view.PlaceOnCell(cellTransform, cellSize);

        if (deckController != null)
        {
            deckController.OnCardPlaced(model.SlotIndex);
        }
    }

    private void OnPlacedStateChanged(bool isPlaced)
    {
        //gérer le state placed ici au besoin

    }

    private void OnDraggingStateChanged(bool isDragging)
    {
        //gérer le state dragging ici au besoin
    }

    private void OnHealthChanged(float newHealth)
    {
        view.SetHealthPercent(model.HealthPercent);
    }

    private void OnDestroyed()
    {
        Debug.Log($"[DefenseCardController] défense détruite");
        if (gridController != null)
        {
            gridController.RemoveDefense(model.Row, model.Column);
        }
        StartCoroutine(DestroySequence());
    }

    private System.Collections.IEnumerator DestroySequence()
    {
        view.FadeOut(0.5f);
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (model != null)
        {
            model.OnPlacedStateChanged -= OnPlacedStateChanged;
            model.OnDraggingStateChanged -= OnDraggingStateChanged;
            model.OnHealthChanged -= OnHealthChanged;
            model.OnDestroyed -= OnDestroyed;
        }
    }
}