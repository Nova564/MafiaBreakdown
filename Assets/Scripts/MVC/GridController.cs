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

    public void SetDeckController(CardDeckController controller)
    {
        deckController = controller;
    }

    private void InitializeGrid()
    {
        gridModel = new GridModel(rows, columns);
        gridView.Initialize(rows, columns);

        gridModel.OnCellStateChanged += OnCellStateChanged;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                GridCellView cellView = gridView.GetCellView(r, c);
                if (cellView != null)
                {
                    AddCellEventHandlers(cellView);
                }
            }
        }
        IsInitialized = true;
    }

    private void AddCellEventHandlers(GridCellView cellView)
    {
        EventTrigger trigger = cellView.gameObject.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = cellView.gameObject.AddComponent<EventTrigger>();
        trigger.triggers.Clear();

        EventTrigger.Entry pointerEnter = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerEnter
        };
        pointerEnter.callback.AddListener((data) => OnCellPointerEnter(cellView, (PointerEventData)data));
        trigger.triggers.Add(pointerEnter);

        EventTrigger.Entry pointerExit = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerExit
        };
        pointerExit.callback.AddListener((data) => OnCellPointerExit(cellView, (PointerEventData)data));
        trigger.triggers.Add(pointerExit);

        EventTrigger.Entry drop = new EventTrigger.Entry
        {
            eventID = EventTriggerType.Drop
        };
        drop.callback.AddListener((data) => OnCellDrop(cellView, (PointerEventData)data));
        trigger.triggers.Add(drop);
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
            Debug.LogWarning($"[GridController] pas de defensecontroller sur l'objet ");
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
            Debug.Log($"[GridController] défense placed a :  ({row}, {column})");

            GridCellView cellView = gridView.GetCellView(row, column);
            if (cellView != null)
            {
                cardController.PlaceOnCell(cellView.RectTransform, gridView.CellSize, row, column, this);
            }

            return true;
        }

        Debug.LogWarning($"[GridController] pas réussi a placer la defense a la ligne :  ({row} colonne : {column})");
        return false;
    }
    public DefenseCardController GetDefenseAt(int row, int column)
    {
        CellState cell = gridModel.GetCell(row, column);
        if (cell != null && cell.IsOccupied && cell.PlacedDefense != null)
        {
            return cell.PlacedDefense.CardController;
        }
        return null;
    }

    public void RemoveDefense(int row, int column)
    {
        gridModel.RemoveDefense(row, column);
    }

    private void OnCellStateChanged(int row, int column, CellState cellState)
    {
        gridView.UpdateCellState(row, column, cellState.IsOccupied);
    }

    private void OnDestroy()
    {
        if (gridModel != null)
        {
            gridModel.OnCellStateChanged -= OnCellStateChanged;
        }
    }
}

public class DefenseData
{
    public CardData CardData { get; set; }
    public DefenseCardController CardController { get; set; }
    public int Row { get; set; }
    public int Column { get; set; }
}