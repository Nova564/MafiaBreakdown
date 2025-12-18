using UnityEngine;

public class DefenseController : MonoBehaviour
{
    private DefenseModel model;
    private DefenseView view;

    private GridController gridController;
    private int row;
    private int column;

    public DefenseModel Model => model;

    private void Awake()
    {
        view = GetComponentInChildren<DefenseView>(true);
        if (view == null)
            view = GetComponent<DefenseView>();
    }

    public void Initialize(CardData cardData, Vector2 cellSize, int row, int column, GridController grid)
    {
        this.row = row;
        this.column = column;
        gridController = grid;

        model = new DefenseModel(cardData);

        if (view != null)
        {
            view.Initialize(cardData, cellSize);
            view.SetHealthPercent(model.HealthPercent);
        }

        model.OnHealthChanged += OnHealthChanged;
        model.OnDestroyed += OnDestroyed;
    }

    public void TakeDamage(float amount)
    {
        model?.TakeDamage(amount);
    }

    private void OnHealthChanged(float _)
    {
        if (view != null)
            view.SetHealthPercent(model.HealthPercent);
    }

    private void OnDestroyed()
    {
        if (gridController != null)
            gridController.RemoveDefense(row, column);

        model.OnHealthChanged -= OnHealthChanged;
        model.OnDestroyed -= OnDestroyed;

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (model != null)
        {
            model.OnHealthChanged -= OnHealthChanged;
            model.OnDestroyed -= OnDestroyed;
        }
    }
}