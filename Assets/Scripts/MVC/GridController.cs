using UnityEngine;
using UnityEngine.EventSystems;

public class GridController : MonoBehaviour
{
    [Header("Grid Configuration")]
    [SerializeField] private int rows = 5;
    [SerializeField] private int columns = 9;

    [Header("References")]
    [SerializeField] private GridView gridView;

    private GridModel gridModel;
    private CardDeckController deckController;

    public GridModel Model => gridModel;
    public GridView View => gridView;
    public bool IsInitialized { get; private set; }

    public int Rows => rows;
    public int Columns => columns;

    private void Awake()
    {
        InitializeGrid();
    }

    private void Start()
    {
        UpdateGridSizes();
    }

    private void Update()
    {
        UpdateGridSizes();
    }

    public void SetDeckController(CardDeckController controller)
    {
        deckController = controller;
    }

    private void InitializeGrid()
    {
        gridModel = new GridModel(
            rows,
            columns,
            gridView.CellWidthPercent,
            gridView.CellHeightPercent,
            gridView.SpacingWidthPercent,
            gridView.SpacingHeightPercent
        );

        gridView.Initialize(rows, columns);

        gridModel.OnCellStateChanged += OnCellStateChanged;
        gridModel.OnGridSizeChanged += OnGridSizeChanged;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                GridCellView cellView = gridView.GetCellView(r, c);
                if (cellView != null)
                {
                    Color cellColor = gridModel.CalculateCellColor(r, Color.white, -0.06f);
                    gridView.InitializeCellView(cellView, r, c, cellColor);
                    AddCellEventHandlers(cellView);
                }
            }
        }

        IsInitialized = true;
    }

    private void UpdateGridSizes()
    {
        Vector2 canvasSize = gridView.GetCanvasSize();
        if (canvasSize != Vector2.zero)
        {
            gridModel.UpdateGridSizes(canvasSize);
        }
    }

    private void AddCellEventHandlers(GridCellView cellView)
    {
        EventTrigger trigger = cellView.gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = cellView.gameObject.AddComponent<EventTrigger>();
        trigger.triggers.Clear();

        AddEventTrigger(trigger, EventTriggerType.PointerEnter,
            (data) => OnCellPointerEnter(cellView, (PointerEventData)data));

        AddEventTrigger(trigger, EventTriggerType.PointerExit,
            (data) => OnCellPointerExit(cellView, (PointerEventData)data));

        AddEventTrigger(trigger, EventTriggerType.Drop,
            (data) => OnCellDrop(cellView, (PointerEventData)data));
    }

    private void AddEventTrigger(EventTrigger trigger, EventTriggerType eventType,
                                  UnityEngine.Events.UnityAction<BaseEventData> callback)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = eventType };
        entry.callback.AddListener(callback);
        trigger.triggers.Add(entry);
    }

    private void OnCellPointerEnter(GridCellView cellView, PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            DefenseCardController draggedCard = eventData.pointerDrag.GetComponent<DefenseCardController>();
            if (draggedCard != null && gridModel.CanPlaceDefense(cellView.Row, cellView.Column))
            {
                gridView.ShowCellHover(cellView.Row, cellView.Column, true);
            }
        }
    }

    private void OnCellPointerExit(GridCellView cellView, PointerEventData eventData)
    {
        CellState cell = gridModel.GetCell(cellView.Row, cellView.Column);
        if (cell != null && !cell.IsOccupied)
        {
            gridView.ShowCellHover(cellView.Row, cellView.Column, false);
        }
    }

    private void OnCellDrop(GridCellView cellView, PointerEventData eventData)
    {
        DefenseCardController cardController = eventData.pointerDrag?.GetComponent<DefenseCardController>();
        if (cardController != null && cardController.Model.CardData != null)
        {
            if (deckController != null)
                deckController.TryPlaceCard(cellView.Row, cellView.Column, cardController);
            else
                TryPlaceDefense(cellView.Row, cellView.Column, cardController);
        }
        else
        {
            Debug.LogWarning("[GridController] Pas de DefenseCardController sur l'objet");
        }
    }

    public bool TryPlaceDefense(int row, int column, DefenseCardController cardController)
    {
        DefenseData defenseData = new DefenseData
        {
            CardData = cardController.Model.CardData,
            CardController = cardController,
            Row = row,
            Column = column
        };

        if (gridModel.PlaceDefense(row, column, defenseData))
        {
            Debug.Log($"[GridController] Défense placée à ({row}, {column})");

            GridCellView cellView = gridView.GetCellView(row, column);
            if (cellView != null)
            {
                cardController.PlaceOnCell(cellView.RectTransform, gridModel.CellSize, row, column, this);
            }

            return true;
        }

       
        return false;
    }

    public DefenseCardController GetDefenseAt(int row, int column)
    {
        return gridModel.GetDefenseControllerAt(row, column);
    }

    public void RemoveDefense(int row, int column)
    {
        gridModel.RemoveDefense(row, column);
    }

    private void OnCellStateChanged(int row, int column, CellState cellState)
    {
        gridView.UpdateCellState(row, column, cellState.IsOccupied);
    }

    private void OnGridSizeChanged(Vector2 cellSize, Vector2 spacing)
    {
        gridView.UpdateGridLayoutSizes(cellSize, spacing);
    }

    private void OnDestroy()
    {
        if (gridModel != null)
        {
            gridModel.OnCellStateChanged -= OnCellStateChanged;
            gridModel.OnGridSizeChanged -= OnGridSizeChanged;
        }
    }
}