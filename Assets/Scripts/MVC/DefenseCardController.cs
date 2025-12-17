using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class DefenseCardController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private DefenseCardModel model;
    private DefenseCardView view;
    private DefenseSpriteView defenseSpriteView;
    private Canvas canvas;
    private CardDeckController deckController;
    private GridController gridController;
    private float attackTimer;

    [Header("Drag Settings")]
    [SerializeField][Range(0.5f, 1.5f)] private float dragWidthMultiplier = 0.7f;
    [SerializeField][Range(0.5f, 1.5f)] private float dragHeightMultiplier = 0.7f;

    [Header("Summon Settings")]
    [SerializeField] private float cardFadeOutDuration = 0.5f;
    [SerializeField] private float vfxWaitDuration = 0.3f;
    [SerializeField] private float spriteSpawnDuration = 0.4f;
    [SerializeField] private float vfxLifetime = 1.5f;

    public DefenseCardModel Model => model;
    public DefenseCardView View => view;
    public DefenseSpriteView DefenseSpriteView => defenseSpriteView;

    private void Awake()
    {
        view = GetComponent<DefenseCardView>();
        canvas = FindFirstObjectByType<Canvas>();
    }

    public void Initialize(CardData cardData, int slotIndex, CardDeckController deckController)
    {
        model = new DefenseCardModel(cardData, slotIndex);
        this.deckController = deckController;

        if (view != null)
        {
            view.Initialize(cardData);
        }

        model.OnPlacedStateChanged += OnPlacedStateChanged;
        model.OnDraggingStateChanged += OnDraggingStateChanged;
        model.OnHealthChanged += OnHealthChanged;
        model.OnDestroyed += OnDestroyed;

        attackTimer = 0f;
    }

    private void Update()
    {
        if (!model.IsPlaced || model.IsDestroyed || defenseSpriteView == null) return;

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

            EnemyController nearestEnemy = FindNearestEnemyInRange();

            if (nearestEnemy != null)
            {
                nearestEnemy.TakeDamage(model.CardData.attackDamage);

                if (defenseSpriteView != null)
                {
                    defenseSpriteView.PlayAttackAnimation();
                }
            }
        }
    }

    private EnemyController FindNearestEnemyInRange()
    {
        if (gridController == null || defenseSpriteView == null)
        {
            return null;
        }

        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        if (spawner == null)
        {
            return null;
        }

        var enemies = spawner.GetActiveEnemies();
        EnemyController nearest = null;
        float minDistance = float.MaxValue;
        Vector3 defenseWorldPos = defenseSpriteView.RectTransform.position;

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
        if (model.IsPlaced || canvas == null || view == null) return;

        model.SetDragging(true);

        view.SetColor(model.CardData.defenseColor);
        view.SetRaycastTarget(false);

        view.PrepareForDrag(canvas.transform, dragWidthMultiplier, dragHeightMultiplier);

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
        if (model.IsPlaced || canvas == null || view == null) return;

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
        if (model.IsPlaced || view == null) return;

        model.SetDragging(false);

        view.SetAlpha(1f);
        view.SetBlocksRaycasts(true);

        StartCoroutine(CheckPlacementAfterDrop());
    }

    private IEnumerator CheckPlacementAfterDrop()
    {
        yield return null;

        if (!model.IsPlaced && view != null)
        {
            view.SetColor(model.CardData.cardColor);
            view.SetRaycastTarget(true);
            view.ReturnToHand();
        }
    }

    public void PlaceOnCell(RectTransform cellTransform, Vector2 cellSize, int row, int column, GridController grid)
    {
        if (model == null || model.CardData == null || view == null)
        {
            Debug.LogError("[DefenseCardController] model ou view et null lors du placement");
            return;
        }

        gridController = grid;
        model.SetPlaced(true, row, column);
        view.PlaceOnCell(cellTransform, cellSize);

        // notifier deckcontroller que la carte est placed
        if (deckController != null)
        {
            deckController.OnCardPlaced(model.SlotIndex);
        }
        StartCoroutine(SummonSequence(cellTransform, cellSize));
    }

    private IEnumerator SummonSequence(RectTransform cellTransform, Vector2 cellSize)
    {
        if (view != null)
        {
            yield return view.PlaySummonFadeOut(cardFadeOutDuration);
        }

        // spawn effet prefab si dispo
        if (model.CardData.summonEffectPrefab != null && view != null)
        {
            VFXSpawner.SpawnUIEffect(
                model.CardData.summonEffectPrefab,  // effetprefab
                view.RectTransform,                  // rectsource
                cellTransform,                       // parent
                vfxLifetime                          // duration
            );
        }
        yield return new WaitForSeconds(vfxWaitDuration);

        // sprite défense création
        GameObject defenseObj = new GameObject($"Defense_{model.CardData.cardName}");
        defenseObj.transform.SetParent(cellTransform, false);

        RectTransform defenseRect = defenseObj.AddComponent<RectTransform>();
        defenseRect.anchorMin = new Vector2(0.5f, 0.5f);
        defenseRect.anchorMax = new Vector2(0.5f, 0.5f);
        defenseRect.pivot = new Vector2(0.5f, 0.5f);
        defenseRect.anchoredPosition = Vector2.zero;
        defenseRect.localScale = Vector3.one;
        defenseRect.sizeDelta = cellSize;

        defenseSpriteView = defenseObj.AddComponent<DefenseSpriteView>();
        defenseSpriteView.Initialize(model.CardData, cellSize);

        // abonnement santé au nouveau sprite
        model.OnHealthChanged -= OnHealthChanged;
        model.OnHealthChanged += OnDefenseSpriteHealthChanged;
        yield return defenseSpriteView.PlaySpawnAnimation(spriteSpawnDuration);

        // detruire seulement view pas controller
        if (view != null && view.gameObject != null && view.gameObject != gameObject)
        {
            Destroy(view.gameObject);
            view = null;
        }
        else if (view != null)
        {
            // si view sur le meme go desactiver
            view.gameObject.SetActive(false);
        }

        if (gameObject != null)
        {
            // controller vivant meme si la carte ne l'est plus pour persister le retour des cartes dans le deck
            Transform controllerContainer = GameObject.Find("DefenseControllers")?.transform;
            if (controllerContainer == null)
            {
                GameObject containerObj = new GameObject("DefenseControllers");
                controllerContainer = containerObj.transform;
                controllerContainer.SetParent(canvas.transform, false);
            }
            transform.SetParent(controllerContainer, true);
        }
    }

    private void OnPlacedStateChanged(bool isPlaced)
    {
        // changement de state 
    }

    private void OnDraggingStateChanged(bool isDragging)
    {
        // peut etre utilisé pour changement lors du state changed du drag
    }

    private void OnHealthChanged(float newHealth)
    {
        if (view != null)
        {
            view.SetHealthPercent(model.HealthPercent);
        }
    }

    private void OnDefenseSpriteHealthChanged(float newHealth)
    {
        if (defenseSpriteView != null)
        {
            defenseSpriteView.SetHealthPercent(model.HealthPercent);
        }
    }

    private void OnDestroyed()
    {
        if (gridController != null)
        {
            gridController.RemoveDefense(model.Row, model.Column);
        }
        StartCoroutine(DestroySequence());
    }

    private IEnumerator DestroySequence()
    {
        if (defenseSpriteView != null)
        {
            defenseSpriteView.FadeOut(0.5f);
        }
        else if (view != null)
        {
            view.FadeOut(0.5f);
        }

        yield return new WaitForSeconds(0.5f);

        if (defenseSpriteView != null && defenseSpriteView.gameObject != null)
        {
            Destroy(defenseSpriteView.gameObject);
        }
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (model != null)
        {
            model.OnPlacedStateChanged -= OnPlacedStateChanged;
            model.OnDraggingStateChanged -= OnDraggingStateChanged;
            model.OnHealthChanged -= OnHealthChanged;
            model.OnHealthChanged -= OnDefenseSpriteHealthChanged;
            model.OnDestroyed -= OnDestroyed;
        }
    }
}