using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DefenseCardController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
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

        if (nearestEnemy != null)
        {
            if (defenseSpriteView != null)
            {
                defenseSpriteView.PlayAttackAnimation();
            }

            if (attackTimer >= attackInterval)
            {
                attackTimer = 0f;
                if (model.CardData.projectileSprite != null && defenseSpriteView != null)
                {
                    nearestEnemy.TakeDamage(model.CardData.attackDamage);
                    defenseSpriteView.FireProjectile(
                        nearestEnemy,
                        model.CardData.attackDamage,
                        null
                    );
                }
                else
                {
                    nearestEnemy.TakeDamage(model.CardData.attackDamage);
                }
            }
        }
        else
        {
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

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (CardInspectController.Instance != null)
        {
            CardInspectController.Instance.SetHoveredCard(this);
        }

        if (!model.IsPlaced && !model.IsDragging)
        {
            model.SetHovering(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (CardInspectController.Instance != null)
        {
            CardInspectController.Instance.ClearHoveredCard(this);
        }

        if (model.IsHovering)
        {
            model.SetHovering(false);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (model.IsPlaced || canvas == null || view == null) return;
        Vector2 originalSize = GetOriginalSize();
        model.StoreDragOrigin(view.RectTransform.parent, view.RectTransform.GetSiblingIndex(), originalSize);
        model.CalculateDragSize(dragWidthMultiplier, dragHeightMultiplier);

        model.SetDragging(true);
        model.SetHovering(false);

        if (animator != null)
        {
            animator.enabled = false;
        }

        view.SetColor(model.CardData.defenseColor);
        view.SetRaycastTarget(false);

        PrepareViewForDrag();

        view.SetAlpha(0.6f);
        view.SetBlocksRaycasts(false);

        UpdateDragPosition(eventData);
        StartCoroutine(DragScaleAnimation());
    }

    private Vector2 GetOriginalSize()
    {
        Vector2 currentSize = Vector2.zero;
        Transform originalParent = view.RectTransform.parent;

        if (originalParent != null)
        {
            LayoutElement layoutElement = originalParent.GetComponent<LayoutElement>();
            if (layoutElement != null)
            {
                currentSize = new Vector2(layoutElement.preferredWidth, layoutElement.preferredHeight);
            }
            else
            {
                RectTransform parentRect = originalParent as RectTransform;
                if (parentRect != null)
                {
                    currentSize = parentRect.rect.size;
                }
                else
                {
                    currentSize = view.RectTransform.rect.size;
                }
            }
        }
        else
        {
            currentSize = view.RectTransform.rect.size;
        }

        return currentSize;
    }

    private void PrepareViewForDrag()
    {
        Vector3 worldPosition = view.RectTransform.position;

        view.SetParent(canvas.transform, false);
        view.SetAnchors(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        view.SetSize(model.DragSize);
        view.SetAnchoredPosition(Vector2.zero);
        view.SetScale(Vector3.one);
        view.SetRotation(Quaternion.identity);

        view.RectTransform.position = worldPosition;
        view.SetActive(true);
    }

    private void UpdateDragPosition(PointerEventData eventData)
    {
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

        UpdateDragPosition(eventData);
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
            ReturnCardToHand();
        }
    }

    private void ReturnCardToHand()
    {
        if (model.OriginalParent != null)
        {
            view.SetParent(model.OriginalParent, false);
            view.SetSiblingIndex(model.OriginalSiblingIndex);

            view.SetAnchors(Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f));
            view.SetSize(Vector2.zero);
            view.SetAnchoredPosition(Vector2.zero);
            view.SetScale(Vector3.one);

            view.SetAlpha(1f);
            view.SetBlocksRaycasts(true);
            view.SetRaycastTarget(true);

            view.UpdateHealthBar(0f, Color.white, false);
            view.SetActive(true);
            view.ForceCanvasUpdate();
        }
    }

    public void PlaceOnCell(RectTransform cellTransform, Vector2 cellSize, int row, int column, GridController grid)
    {
        if (model == null || model.CardData == null || view == null)
        {
            Debug.LogError("[DefenseCardController] model ou view est null lors du placement");
            return;
        }

        gridController = grid;
        model.SetPlaced(true, row, column);

        if (animator != null)
        {
            animator.enabled = false;
        }

        PlaceViewOnCell(cellTransform, cellSize);
        view.SetAlpha(1f);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCardPlacedSound();
        }

        if (deckController != null)
        {
            deckController.OnCardPlaced(model.SlotIndex);
        }
        StartCoroutine(SummonSequence(cellTransform, cellSize));
    }

    private void PlaceViewOnCell(RectTransform cellTransform, Vector2 cellSize)
    {
        view.SetParent(cellTransform, false);
        view.SetAnchors(new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        view.SetAnchoredPosition(Vector2.zero);
        view.SetRotation(Quaternion.identity);
        view.SetScale(Vector3.one);
        view.SetSize(cellSize);

        view.ForceCanvasUpdate();

        view.SetRaycastTarget(false);
        view.SetBlocksRaycasts(false);
        view.UpdateHealthBar(model.HealthPercent, model.GetHealthBarColor(), model.ShouldShowHealthBar());
        view.SetActive(true);
    }

    private IEnumerator SummonSequence(RectTransform cellTransform, Vector2 cellSize)
    {
        if (view != null)
        {
            yield return view.AnimateFadeOut(cardFadeOutDuration, Vector3.one, Vector3.one * 0.8f);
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

            view.SetScale(Vector3.one * scale);
            yield return null;
        }
        view.SetScale(Vector3.one);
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
            view.UpdateHealthBar(model.HealthPercent, model.GetHealthBarColor(), model.ShouldShowHealthBar());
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
            model.OnHoveringStateChanged -= OnHoveringStateChanged;
            model.OnHealthChanged -= OnHealthChanged;
            model.OnHealthChanged -= OnDefenseSpriteHealthChanged;
            model.OnDestroyed -= OnDestroyed;
        }
    }
}