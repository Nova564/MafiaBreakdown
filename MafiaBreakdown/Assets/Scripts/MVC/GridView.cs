using UnityEngine;
using UnityEngine.UI;

public class GridView : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private Vector2 cellSize = new Vector2(100f, 100f);
    [SerializeField] private Vector2 spacing = new Vector2(10f, 10f);

    [Header("References")]
    [SerializeField] private RectTransform gridContainer;

    [Header("Colors")]
    [SerializeField] private Color emptyColor = new Color(1f, 1f, 1f, 0.3f);
    [SerializeField] private Color occupiedColor = new Color(0.5f, 1f, 0.5f, 0.5f);
    [SerializeField] private Color hoverColor = new Color(1f, 1f, 0.5f, 0.5f);

    private GridCellView[,] cellViews;
    private GridLayoutGroup gridLayoutGroup;

    public Vector2 CellSize => cellSize;
    public Vector2 Spacing => spacing;
    public RectTransform GridContainer => gridContainer;

    public void Initialize(int rows, int columns)
    {
        SetupGridLayout(columns);
        CreateCellViews(rows, columns);
    }

    private void SetupGridLayout(int columns)
    {
        if (gridLayoutGroup == null)
            gridLayoutGroup = gridContainer.GetComponent<GridLayoutGroup>();

        if (gridLayoutGroup == null)
            gridLayoutGroup = gridContainer.gameObject.AddComponent<GridLayoutGroup>();

        gridLayoutGroup.cellSize = cellSize;
        gridLayoutGroup.spacing = spacing;
        gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayoutGroup.constraintCount = columns;
        gridLayoutGroup.startCorner = GridLayoutGroup.Corner.UpperLeft;
        gridLayoutGroup.startAxis = GridLayoutGroup.Axis.Horizontal;
        gridLayoutGroup.childAlignment = TextAnchor.MiddleCenter;
    }

    private void CreateCellViews(int rows, int columns)
    {
        ClearCellViews();
        cellViews = new GridCellView[rows, columns];

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                GameObject cellObj = new GameObject($"Cell_{row}_{col}"); //debug name
                cellObj.transform.SetParent(gridContainer);

                Image cellImage = cellObj.AddComponent<Image>();
                cellImage.color = emptyColor;

                GridCellView cellView = cellObj.AddComponent<GridCellView>();
                cellView.Initialize(row, col, emptyColor, occupiedColor, hoverColor);

                cellViews[row, col] = cellView;
            }
        }
    }

    public GridCellView GetCellView(int row, int column)
    {
        if (cellViews != null && row >= 0 && row < cellViews.GetLength(0) &&
            column >= 0 && column < cellViews.GetLength(1))
        {
            return cellViews[row, column];
        }
        return null;
    }

    public void UpdateCellState(int row, int column, bool isOccupied)
    {
        GridCellView cellView = GetCellView(row, column);
        if (cellView != null)
        {
            cellView.SetOccupied(isOccupied);
        }
    }

    public void ShowCellHover(int row, int column, bool show)
    {
        GridCellView cellView = GetCellView(row, column);
        if (cellView != null)
        {
            if (show)
                cellView.SetHover();
            else
                cellView.SetEmpty();
        }
    }

    private void ClearCellViews()
    {
        if (gridContainer == null) return;

        for (int i = gridContainer.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(gridContainer.GetChild(i).gameObject);
        }

        cellViews = null;
    }
}