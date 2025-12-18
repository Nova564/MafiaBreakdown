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
    private Animator animator;

    [Header("Drag Settings")]
    [SerializeField][Range(0.5f, 1.5f)] private float dragWidthMultiplier = 0.7f;
    [SerializeField][Range(0.5f, 1.5f)] private float dragHeightMultiplier = 0.7f;

    [Header("Drag Animation Settings")]
    [SerializeField][Range(0.8f, 1.0f)] private float dragScaleMin = 0.9f;
    [SerializeField][Range(1.0f, 1.3f)] private float dragScaleMax = 1.2f;
    [SerializeField][Range(1f, 10f)] private float dragScaleSpeed = 5f;

    [Header("Summon Settings")]
    [SerializeField] private float cardFadeOutDuration = 0.5f;
    [SerializeField] private float vfxWaitDuration = 0.3f;
    [SerializeField] private float spriteSpawnDuration = 0.4f;
    [SerializeField] private float vfxLifetime = 1.5f;

    [Header("Death Settings")]
    [SerializeField] private float deathFadeOutDuration = 0.5f;

    public DefenseCardModel Model => model;
    public DefenseCardView View => view;
    public DefenseSpriteView DefenseSpriteView => defenseSpriteView;

    private void Awake()
    {
        view = GetComponent<DefenseCardView>();
        animator = GetComponent<Animator>();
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
        model.OnHoveringStateChanged += OnHoveringStateChanged;
        model.OnHealthChanged += OnHealthChanged;
        model.OnDestroyed += OnDestroyed;

        attackTimer = 0f;

        if (animator != null)
        {
            StartCoroutine(TriggerSpawnAnimationOnce());
        }
    }

    private IEnumerator TriggerSpawnAnimationOnce()
    {
        yield return null;

        if (animator != null)
        {
            animator.SetTrigger("IsSpawning");
            model.MarkSpawnAnimationPlayed();
        }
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

        EnemyController nearestEnemy = FindNearestEnemyInRange();

        // Gérer l'état d'attaque
        if (nearestEnemy != null)
        {
            // Activer l'animation d'attaque
            if (defenseSpriteView != null)
            {
                defenseSpriteView.PlayAttackAnimation();
            }

            // Tirer selon l'intervalle
            if (attackTimer >= attackInterval)
            {
                attackTimer = 0f;

                // Vérifier si c'est une attaque à projectile
                if (model.CardData.projectileSprite != null && defenseSpriteView != null)
                {
                    // Attaque avec projectile
                    defenseSpriteView.FireProjectile(
                        nearestEnemy,
                        model.CardData.attackDamage,
                        (enemy, dmg) =>
                        {
                            if (enemy != null && enemy.Model != null && enemy.Model.IsAlive)
                            {
                                enemy.TakeDamage(dmg);
                            }
                        });
                }
                else
                {
                    // Dégâts instantanés (corps à corps)
                    nearestEnemy.TakeDamage(model.CardData.attackDamage);
                }
            }
        }
        else
        {
            // Plus d'ennemi, retour à l'idle
            if (defenseSpriteView != null)
            {
                defenseSpriteView.PlayIdleAnimation();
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

    public void OnPointerEnter()
    {
        if (!model.IsPlaced && !model.IsDragging)
        {
            model.SetHovering(true);
        }
    }

    public void OnPointerExit()
    {
        if (model.IsHovering)
        {
            model.SetHovering(false);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (model.IsPlaced || canvas == null || view == null) return;

        model.SetDragging(true);
        model.SetHovering(false);

        if (animator != null)
        {
            animator.enabled = false;
        }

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

        StartCoroutine(DragScaleAnimation());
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

        if (animator != null)
        {
            animator.enabled = true;
        }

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

        if (animator != null)
        {
            animator.enabled = false;
        }

        view.PlaceOnCell(cellTransform, cellSize);
        view.SetAlpha(1f);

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

        if (model.CardData.summonEffectPrefab != null && view != null)
        {
            VFXSpawner.SpawnUIEffect(
                model.CardData.summonEffectPrefab,
                view.RectTransform,
                cellTransform,
                vfxLifetime
            );
        }
        yield return new WaitForSeconds(vfxWaitDuration);

        defenseSpriteView = gameObject.AddComponent<DefenseSpriteView>();
        defenseSpriteView.Initialize(model.CardData, cellSize);

        model.OnHealthChanged -= OnHealthChanged;
        model.OnHealthChanged += OnDefenseSpriteHealthChanged;

        // Fade-in alpha uniquement
        yield return defenseSpriteView.PlaySpawnFadeIn(spriteSpawnDuration);
    }

    private IEnumerator DragScaleAnimation()
    {
        if (view == null || view.RectTransform == null) yield break;

        float time = 0f;

        while (model.IsDragging)
        {
            time += Time.deltaTime * dragScaleSpeed;

            float normalizedValue = (Mathf.Sin(time) + 1f) * 0.5f; 
            float scale = Mathf.Lerp(dragScaleMin, dragScaleMax, normalizedValue);

            view.RectTransform.localScale = Vector3.one * scale;
            yield return null;
        }
        view.RectTransform.localScale = Vector3.one;
    }

    private void OnPlacedStateChanged(bool isPlaced)
    {
        //placed state changed 
    }

    private void OnDraggingStateChanged(bool isDragging)
    {
        // gère state changed si besoin
    }

    private void OnHoveringStateChanged(bool isHovering)
    {
        if (animator != null && !model.IsPlaced && !model.IsDragging)
        {
            animator.SetBool("IsHovering", isHovering);
        }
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
            yield return defenseSpriteView.PlayDeathSequence(deathFadeOutDuration);
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (model != null)
        {
            model.OnPlacedStateChanged -= OnPlacedStateChanged;
            model.OnDraggingStateChanged -= OnDraggingStateChanged;
            model.OnHoveringStateChanged -= OnHoveringStateChanged;
            model.OnHealthChanged -= OnHealthChanged;
            model.OnHealthChanged -= OnDefenseSpriteHealthChanged;
            model.OnDestroyed -= OnDestroyed;
        }
    }
}